<?php

namespace App\Controller;

use App\Entity\Messagerie;
use App\Entity\User;
use App\Service\NotificationService;
use Doctrine\ORM\EntityManagerInterface;
use Symfony\Bundle\FrameworkBundle\Controller\AbstractController;
use Symfony\Component\HttpFoundation\Request;
use Symfony\Component\HttpFoundation\Response;
use Symfony\Component\HttpFoundation\JsonResponse;
use Symfony\Component\Routing\Annotation\Route;

#[Route('/messagerie')]
class MessagerieController extends AbstractController
{
    public function __construct(
        private EntityManagerInterface $entityManager,
        private NotificationService $notificationService
    ) {}

    #[Route('/', name: 'messagerie_index')]
    public function index(): Response
    {
        $user = $this->getUser();
        if (!$user) return $this->redirectToRoute('login');

        // Optimisation : récupère les contacts et infos en une seule requête SQL
        $conversations = $this->entityManager->getRepository(Messagerie::class)
            ->findConversationsByUserWithContact($user);

        return $this->render('messagerie/index.html.twig', [
            'contacts' => $conversations
        ]);
    }

    #[Route('/conversation/{id}', name: 'messagerie_conversation')]
    public function conversation(User $contact): Response
    {
        $user = $this->getUser();

        $messages = $this->entityManager->getRepository(Messagerie::class)
            ->findConversationMessagesWithUsers($user, $contact, 50);

        $this->entityManager->getRepository(Messagerie::class)
            ->markAsRead($user, $contact);

        return $this->render('messagerie/conversation.html.twig', [
            'contact' => $contact,
            'messages' => array_reverse($messages),
        ]);
    }

    // Route pour envoyer un message via AJAX
    #[Route('/envoyer', name: 'messagerie_envoyer', methods: ['POST'])]
    public function envoyerMessage(Request $request): JsonResponse
    {
        $data = json_decode($request->getContent(), true);

        if (!$data || !isset($data['destinataire_id'], $data['contenu'])) {
            return $this->json(['success' => false, 'error' => 'Données invalides']);
        }

        $contenu = trim($data['contenu']);
        if (empty($contenu) || strlen($contenu) > 1000) {
            return $this->json(['success' => false, 'error' => 'Message trop long']);
        }

        try {
            // La doctrine devrait aller vite maintenant
            $destinataire = $this->entityManager->getRepository(User::class)->find($data['destinataire_id']);
            if (!$destinataire) {
                return $this->json(['success' => false, 'error' => 'Destinataire non trouvé']);
            }
            $user = $this->getUser();
            if (!$user) {
                return $this->json(['success' => false, 'error' => 'Utilisateur non connecté']);
            }
            // Création du message
            $message = new Messagerie();
            $message->setExpediteur($user);
            $message->setDestinataire($destinataire);
            $message->setContenu($contenu);
            $message->setDateEnvoi(new \DateTime());
            $message->setLu(false);
            $this->entityManager->persist($message);
            $this->entityManager->flush();
            $messageId = $message->getId();
            // Création de la notification
            $this->notificationService->creerNotificationMessage($destinataire, $user);
            // Retourne le message envoyé
            if (!$messageId) {
                return $this->json(['success' => false, 'error' => 'Erreur lors de l\'envoi du message']);
            }
            // Retourne le message envoyé
            return $this->json([
                'success' => true,
                'message' => [
                    'id' => $messageId,
                    'contenu' => $contenu,
                    'date' => $message->getDateEnvoi()->format('H:i')
                ]
            ]);

        } catch (\Exception $e) {
            return $this->json(['success' => false, 'error' => 'Erreur serveur: ' . $e->getMessage()]);
        }
    }

    // Route pour récupérer les nouveaux messages depuis un contact
    // Utilisée par le client pour vérifier les nouveaux messages
    // depuis un contact spécifique (e, gros, vérification périodique de nouveaux messages)
    #[Route('/api/nouveaux/{contact_id}', name: 'messagerie_api_nouveaux')]
    public function apiNouveauxMessages(int $contact_id, Request $request): JsonResponse
    {
        $user = $this->getUser();
        $contact = $this->entityManager->getRepository(User::class)->find($contact_id);
        $sinceId = $request->query->get('since_id', 0);

        if (!$contact) {
            return $this->json(['success' => false]);
        }

        try {
            $messages = $this->entityManager->createQueryBuilder()
                ->select('m')
                ->from(Messagerie::class, 'm')
                ->where('m.id > :since_id')
                ->andWhere('(m.expediteur = :contact AND m.destinataire = :user)')
                ->setParameter('since_id', $sinceId)
                ->setParameter('user', $user)
                ->setParameter('contact', $contact)
                ->orderBy('m.dateEnvoi', 'ASC')
                ->getQuery()
                ->getResult();

            $messagesArray = [];
            foreach ($messages as $message) {
                $messagesArray[] = [
                    'id' => $message->getId(),
                    'contenu' => $message->getContenu(),
                    'date' => $message->getDateEnvoi()->format('H:i')
                ];
            }

            return $this->json([
                'success' => true,
                'messages' => $messagesArray
            ]);

        } catch (\Exception $e) {
            return $this->json(['success' => false, 'error' => $e->getMessage()]);
        }
    }

    #[Route('/test-insert', name: 'test_insert')]
    public function testInsert(): JsonResponse
    {
        try {
            $conn = $this->entityManager->getConnection();
            
            $sql = "INSERT INTO messagerie (expediteur_id, destinataire_id, contenu, date_envoi, lu) 
                    VALUES (1, 2, 'Test message', NOW(), 0)";
            
            $conn->executeStatement($sql);
            $messageId = $conn->lastInsertId();

            return $this->json(['success' => true, 'id' => $messageId]);

        } catch (\Exception $e) {
            return $this->json(['success' => false, 'error' => $e->getMessage()]);
        }
    }

    #[Route('/test-envoyer', name: 'test_envoyer', methods: ['GET', 'POST'])]
    public function testEnvoyer(Request $request): JsonResponse
    {
        // Test GET simple
        if ($request->isMethod('GET')) {
            return $this->json([
                'method' => 'GET',
                'user_id' => $this->getUser()?->getId(),
                'user_email' => $this->getUser()?->getEmail()
            ]);
        }

        // Test POST avec les mêmes données que /envoyer
        $rawContent = $request->getContent();
        $data = json_decode($rawContent, true);
        
        return $this->json([
            'method' => 'POST',
            'raw_content' => $rawContent,
            'parsed_data' => $data,
            'user_id' => $this->getUser()?->getId(),
            'headers' => [
                'content_type' => $request->headers->get('Content-Type'),
                'user_agent' => $request->headers->get('User-Agent')
            ]
        ]);
    }
}