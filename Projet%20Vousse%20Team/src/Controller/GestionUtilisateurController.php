<?php

namespace App\Controller;

use App\Entity\OffreCovoiturage;
use App\Entity\Tags;
use App\Service\NotificationService;
use Symfony\Bundle\FrameworkBundle\Controller\AbstractController;
use Symfony\Bundle\SecurityBundle\Security;
use Symfony\Component\HttpFoundation\Response;
use Symfony\Component\HttpFoundation\Session\SessionInterface;
use Symfony\Component\Routing\Attribute\Route;
use Symfony\Component\Security\Csrf\TokenStorage\TokenStorageInterface;
use Symfony\Component\Security\Http\Authentication\AuthenticationUtils;
use Symfony\Component\HttpFoundation\Request;
use Doctrine\ORM\EntityManagerInterface;
use App\Form\InscriptionType;
use App\Form\InfoUtilisateurType;
use App\Form\MdpOublierType;
use App\Form\DeleteUserType;
use App\Form\OffreCovoiturageType;
use App\Entity\User;
use App\Entity\UserData;

final class GestionUtilisateurController extends AbstractController
{
    #[Route('/', name: 'home')]
    public function home(): Response
    {
        return $this->render('gestion_utilisateur/home.html.twig', [
            'controller_name' => 'GestionUtilisateurController',
        ]);
    }

    #[Route('/inscription', name: 'create_account')]
    public function index(Request $request, EntityManagerInterface $entityManager): Response
    {
        $utilisateur = new User();
        $form = $this->createForm(InscriptionType::class, $utilisateur);
        $form->handleRequest($request);

        $hash = password_hash($utilisateur->getPassword(), PASSWORD_DEFAULT);

        if ($form->isSubmitted() && $form->isValid()) {
            $utilisateur->setPassword($hash);
            $entityManager->persist($utilisateur);
            $entityManager->flush();

            $userData = new UserData();
            $userData->setUserID($utilisateur);
            $entityManager->persist($userData);
            $entityManager->flush();

            return $this->redirectToRoute('home');
        }

        return $this->render('gestion_utilisateur/inscription.html.twig', [
            'controller_name' => 'GestionUtilisateurController',
            'form' => $form->createView(),
        ]);
    }
    
    #[Route(path: '/connexion', name: 'login')]
    public function login(AuthenticationUtils $authenticationUtils): Response
    {
        // get the login error if there is one
        $error = $authenticationUtils->getLastAuthenticationError();

        // last username entered by the user
        $lastUsername = $authenticationUtils->getLastUsername();

//        if ($this->getUser()) {
//            return $this->redirectToRoute('home');
//        }

        return $this->render('security/login.html.twig', [
            'last_username' => $lastUsername,
            'error' => $error,
        ]);
    }

    #[Route(path: '/deconnexion', name: 'logout')]
    public function logout(): void
    {
        throw new \LogicException('This method can be blank - it will be intercepted by the logout key on your firewall.');
    }

    #[Route('/mdpoublier', name: 'mot_de_passe_oublie')]
    public function mdpoublier(Request $request, EntityManagerInterface $entityManager): Response
    {
        $form = $this->createForm(MdpOublierType::class);
        $form->handleRequest($request);

        if ($form->isSubmitted() && $form->isValid()) {

            $email = $form->get('email')->getData();
            $password = $form->get('password')->getData();

            $user = $entityManager->getRepository(User::class)->findOneBy(['email' => $email]);

            if ($user) {
                $hash = password_hash($password, PASSWORD_DEFAULT);
                $user->setPassword($hash);
                $entityManager->persist($user);
                $entityManager->flush();

                return $this->redirectToRoute('login');
            }
        }

        return $this->render('gestion_utilisateur/mdpOublier.html.twig', [
            'controller_name' => 'GestionUtilisateurController',
            'form' => $form->createView(),
        ]);
    }

    #[Route(path: '/profil', name: 'profil')]
    public function profil(Request $request, EntityManagerInterface $entityManager): Response
    {
        $thisUserData = $this->getUser()->getUserData();

        return $this->render('gestion_utilisateur/pageUtilisateur.html.twig', [
            'controller_name' => 'GestionUtilisateurController',
            'thisUserData' => $thisUserData,
        ]);
    }


    // Modification des informations de l'utilisateur si l'envie lui prend
    #[Route(path: '/editInfoUtilisateur', name: 'editInfoUtilisateur')]
    public function editInfoUtilisateur(Request $request, EntityManagerInterface $entityManager): Response
    {
        $thisUserData = $this->getUser()->getUserData();

        $form = $this->createForm(InfoUtilisateurType::class, $thisUserData);
        $form->handleRequest($request);

        if ($form->isSubmitted() && $form->isValid()) {
            $entityManager->persist($thisUserData);
            $entityManager->flush();

            return $this->redirectToRoute('profil');
        }

        return $this->render('gestion_utilisateur/editInfoUtilisateur.html.twig', [
            'controller_name' => 'GestionUtilisateurController',
            'form' => $form->createView(),
        ]);
    }

    #[Route(path: '/deleteUser', name: 'deleteUser')]
    public function deleteUser(
        Request $request,
        EntityManagerInterface $entityManager,
        Security $security,  // Utilisation de Security pour déconnecter proprement
        SessionInterface $session
    ): Response {
        $form = $this->createForm(DeleteUserType::class);
        $form->handleRequest($request);

        if ($form->isSubmitted() && $form->isValid()) {
            $user = $this->getUser();

            // Déconnexion propre de l'utilisateur
            $security->logout(false);
            $session->invalidate();

            // Suppression de l'utilisateur, c'est cool quand c'est préfait
            $entityManager->remove($user);
            $entityManager->flush();

            // Redirection après suppression
            return $this->redirectToRoute('home');
        }

        return $this->render('gestion_utilisateur/deleteUser.html.twig', [
            'controller_name' => 'GestionUtilisateurController',
            'form' => $form->createView(),
        ]);
    }

    // Liste de tout les planning
    #[Route(path: '/Planning', name: 'planning')]
    public function planning(): Response
    {
        $API_URL = 'http://172.16.124.39/Vousse/GetAllPlanif';
        $reponse = file_get_contents($API_URL);

        if ($reponse === false) {
            throw new \Exception('Erreur lors de la récupération des données depuis l\'API');
        }

        $data = json_decode($reponse, true);

        if (json_last_error() !== JSON_ERROR_NONE) {
            throw new \Exception('Erreur lors du décodage des données JSON : ' . json_last_error_msg());
        }

        return $this->render('planning/planning.html.twig', [
            'controller_name' => 'GestionUtilisateurController',
            'planning' => $data,
        ]);
    }

    // Affichage d'un planning spécifique selon son ID de planning fournit par l'API
    #[Route(path: '/Planning/{id}', name: 'planning_id')]
    public function planningId(int $id): Response
    {
        $API_URL = 'http://172.16.124.39/Vousse/GetByIdPlanif/' . $id; // en raison de coupe budgétaire, pas de HTTPS :) bonne chance
        $reponse = file_get_contents($API_URL);
        if ($reponse === false) {
            throw new \Exception('Erreur lors de la récupération des données depuis l\'API');
        }
        $data = json_decode($reponse, true);
        if (json_last_error() !== JSON_ERROR_NONE) {
            throw new \Exception('Erreur lors du décodage des données JSON : ' . json_last_error_msg());
        }
        return $this->render('planning/planningId.html.twig', [
            'controller_name' => 'GestionUtilisateurController',
            'planning' => $data,
        ]);
    }

    // crée une offre de covoiturage
    #[Route(path: '/Planning/{id}/OffreCoVoiturage/Creer', name: 'planning_offre_covoiturage_creer')]
    public function planningCreationCoVoiturage(int $id, Request $request, EntityManagerInterface $entityManager): Response
    {
        $OffreCovoiturage = new OffreCovoiturage();
        $OffreCovoiturage->setIdPlannification($id);
        $OffreCovoiturage->setUserID($this->getUser());
        $form = $this->createForm(OffreCovoiturageType::class, $OffreCovoiturage);
        $form->handleRequest($request);

        if ($form->isSubmitted()) {
    
            // Récupérer les tags directement
            $formData = $request->request->all();
            $tagsIds = $formData['offre_covoiturage']['tags'] ?? [];
            
            // L'hopital sait ou me trouvé après ça
            if ($form->isValid() || count($form->getErrors(true)) == 1) {
                
                // Ajouter les tags
                foreach ($tagsIds as $tagId) {
                    $tag = $entityManager->getRepository(Tags::class)->find((int)$tagId);
                    if ($tag) {
                        $tag->addOffreCoVoiturage($OffreCovoiturage);
                    }
                }
            
                // Sauvegarder car sinon c'est sur que SA VA PAS MARCHER
                $entityManager->persist($OffreCovoiturage);
                $entityManager->flush();
                
                $this->addFlash('success', 'Offre créée !');
                return $this->redirectToRoute('planning_id', ['id' => $id]);
            }
        }

        return $this->render('planning/creationOffreCovoiturage.html.twig', [
            'controller_name' => 'GestionUtilisateurController',
            'form' => $form->createView(),
        ]);
    }

    // Affichage de la liste des offres de covoiturage en lien avec l'ID de planning
    #[Route(path: '/Planning/{id}/OffreCoVoiturage' , name: 'planning_offre_covoiturage')]
    public function planningOffreCovoiturage(int $id, EntityManagerInterface $entityManager): Response
    {
        $offresCovoiturage = $entityManager->getRepository(OffreCovoiturage::class)->findBy(['id_Plannification' => $id]);

        // Récupérer tous les tags disponibles
        $tags = $entityManager->getRepository(Tags::class)->findAll();

        // Extraire les noms des tags pour l'affichage
        $tagNames = [];
        foreach ($tags as $tag) {
            $tagNames[] = $tag->getNom();
        }

        return $this->render('planning/planningCoVoiturage.html.twig', [
            'controller_name' => 'GestionUtilisateurController',
            'offresCovoiturage' => $offresCovoiturage,
            'planningId' => $id,
            'tags' => $tagNames,
        ]);
    }

    // Affichage d'une offre de covoiturage spécifique selon son ID
    #[Route(path: '/Planning/{id}/OffreCoVoiturage/{offreId}', name: 'planning_offre_covoiturage_id')]
    public function planningOffreCovoiturageId(int $id, int $offreId, EntityManagerInterface $entityManager): Response
    {
        $offreCovoiturage = $entityManager->getRepository(OffreCovoiturage::class)->find($offreId);
        if (!$offreCovoiturage || $offreCovoiturage->getIdPlannification() !== $id) {
            throw $this->createNotFoundException('Offre de covoiturage non trouvée pour ce planning.'); 
        }
        $tags = $offreCovoiturage->getTags();
        $tagNames = [];
        foreach ($tags as $tag) {
            $tagNames[] = $tag->getNom();
        }
        return $this->render('planning/planningCoVoiturageId.html.twig', [
            'controller_name' => 'GestionUtilisateurController',
            'offreCovoiturage' => $offreCovoiturage,
            'planningId' => $id,
            'tags' => $tagNames,
        ]);
    }

    #[Route(path: '/Planning/{id}/OffreCoVoiturage/{offreId}/rejoindre', name: 'rejoindre_covoiturage', methods: ['POST'])]
    public function rejoindrCovoiturage(
        int $id, 
        int $offreId, 
        EntityManagerInterface $entityManager,
        NotificationService $notificationService
    ): Response
    {
        $user = $this->getUser();
        $offre = $entityManager->getRepository(OffreCovoiturage::class)->find($offreId);

        if (!$offre || $offre->getIdPlannification() !== $id) {
            $this->addFlash('error', 'Offre introuvable');
            return $this->redirectToRoute('planning_offre_covoiturage', ['id' => $id]);
        }

        // Vérifications
        if ($offre->getUserID() === $user) {
            $this->addFlash('error', 'Vous ne pouvez pas rejoindre votre propre offre');
            return $this->redirectToRoute('planning_offre_covoiturage_id', ['id' => $id, 'offreId' => $offreId]);
        }

        if ($offre->getPassagers()->contains($user)) {
            $this->addFlash('warning', 'Vous participez déjà à ce covoiturage');
            return $this->redirectToRoute('planning_offre_covoiturage_id', ['id' => $id, 'offreId' => $offreId]);
        }
        // Vraiment quel vérifications (j'en ai marre)
        if (!$offre->hasPlacesDisponibles()) {
            $this->addFlash('error', 'Plus de places disponibles');
            return $this->redirectToRoute('planning_offre_covoiturage_id', ['id' => $id, 'offreId' => $offreId]);
        }

        try {
            // Ajouter le passager
            $offre->addPassager($user);
            
            // Marquer comme complet si nécessaire
            if (!$offre->hasPlacesDisponibles()) {
                $offre->setComplet(true);
            }

            $entityManager->flush();

            // Créer notification pour le propriétaire
            $notificationService->creerNotificationCovoiturage($offre->getUserID(), $user, $offre);

            $this->addFlash('success', 'Vous avez rejoint le covoiturage !');
            
        } catch (\Exception $e) {
            $this->addFlash('error', 'Erreur lors de l\'ajout au covoiturage');
        }

        return $this->redirectToRoute('planning_offre_covoiturage_id', ['id' => $id, 'offreId' => $offreId]);
    }

    #[Route(path: '/Planning/{id}/OffreCoVoiturage/{offreId}/quitter', name: 'quitter_covoiturage', methods: ['POST'])]
    public function quitterCovoiturage(
        int $id, 
        int $offreId, 
        EntityManagerInterface $entityManager
    ): Response
    {
        $user = $this->getUser();
        $offre = $entityManager->getRepository(OffreCovoiturage::class)->find($offreId);

        if (!$offre || $offre->getIdPlannification() !== $id) {
            $this->addFlash('error', 'Offre introuvable');
            return $this->redirectToRoute('planning_offre_covoiturage', ['id' => $id]);
        }

        if (!$offre->getPassagers()->contains($user)) {
            $this->addFlash('warning', 'Vous ne participez pas à ce covoiturage');
            return $this->redirectToRoute('planning_offre_covoiturage_id', ['id' => $id, 'offreId' => $offreId]);
        }

        try {
            // Retirer le passager
            $offre->removePassager($user);
            
            // Marquer comme non complet
            $offre->setComplet(false);

            $entityManager->flush();

            $this->addFlash('success', 'Vous avez quitté le covoiturage');
            
        } catch (\Exception $e) {
            $this->addFlash('error', 'Erreur lors de la sortie du covoiturage');
        }

        return $this->redirectToRoute('planning_offre_covoiturage_id', ['id' => $id, 'offreId' => $offreId]);
    }
}
