<?php
// filepath: src/Controller/SseController.php

namespace App\Controller;

use App\Entity\Messagerie;
use App\Entity\Notification;
use Doctrine\ORM\EntityManagerInterface;
use Symfony\Bundle\FrameworkBundle\Controller\AbstractController;
use Symfony\Component\HttpFoundation\Request;
use Symfony\Component\HttpFoundation\StreamedResponse;
use Symfony\Component\Routing\Annotation\Route;

class SseController extends AbstractController
{
    // Route pour le SSE (Server-Sent Events)
    // Permet de streamer les événements en temps réel pour un utilisateur spécifique
    // ça permet d'actualiser les compteurs de messages et notifications non lus
    #[Route('/sse/events/{userId}', name: 'sse_events')]
    public function streamEvents(int $userId, Request $request, EntityManagerInterface $entityManager): StreamedResponse
    {
        $user = $this->getUser();
        if (!$user || $user->getId() !== $userId) {
            throw $this->createAccessDeniedException();
        }

        $response = new StreamedResponse();
        $response->headers->set('Content-Type', 'text/event-stream');
        $response->headers->set('Cache-Control', 'no-cache');
        $response->headers->set('Connection', 'keep-alive');

        $response->setCallback(function() use ($user, $entityManager) {
            // Message de début
            echo "data: " . json_encode(['type' => 'connected', 'user_id' => $user->getId()]) . "\n\n";
            
            if (ob_get_level()) {
                ob_flush();
            }
            flush();
            
            $iterations = 0;
            $maxIterations = 24; // 2 minutes max
            
            while ($iterations < $maxIterations && connection_status() === CONNECTION_NORMAL) {
                try {
                    // Compteurs simples """Simple"""
                    $messagesRepo = $entityManager->getRepository(Messagerie::class);
                    $notificationsRepo = $entityManager->getRepository(Notification::class);
                    
                    $messagesNonLus = $messagesRepo->countUnreadMessages($user);
                    $notificationsNonLues = $notificationsRepo->countUnreadByUser($user);

                    echo "event: counters\n";
                    echo "data: " . json_encode([
                        'messages_non_lus' => $messagesNonLus,
                        'notifications_non_lues' => $notificationsNonLues,
                        'timestamp' => time()
                    ]) . "\n\n";

                    // Heartbeat simple
                    if ($iterations % 3 === 0) {
                        echo "event: heartbeat\n";
                        echo "data: " . json_encode(['timestamp' => time()]) . "\n\n";
                    }

                    if (ob_get_level()) {
                        ob_flush();
                    }
                    flush();

                    sleep(5);
                    $iterations++;

                } catch (\Exception $e) {
                    error_log("SSE Error: " . $e->getMessage());
                    echo "event: error\n";
                    echo "data: " . json_encode(['error' => 'Erreur serveur']) . "\n\n";
                    
                    if (ob_get_level()) {
                        ob_flush();
                    }
                    flush();
                    break;
                }
            }

            // Fin propre (NORMALEMENT)
            echo "event: close\n";
            echo "data: " . json_encode(['message' => 'Connexion fermée']) . "\n\n";
            
            if (ob_get_level()) {
                ob_flush();
            }
            flush();
        });

        return $response;
    }
}