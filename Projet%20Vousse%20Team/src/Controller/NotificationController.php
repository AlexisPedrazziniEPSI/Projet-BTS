<?php

namespace App\Controller;

use App\Entity\Notification;
use Doctrine\ORM\EntityManagerInterface;
use Symfony\Bundle\FrameworkBundle\Controller\AbstractController;
use Symfony\Component\HttpFoundation\JsonResponse;
use Symfony\Component\Routing\Annotation\Route;

#[Route('/notifications')]
class NotificationController extends AbstractController
{
    // le nom de route résume bien
    #[Route('/marquer-lu/{id}', name: 'notifications_marquer_lu', methods: ['POST'])]
    public function marquerLu(int $id, EntityManagerInterface $entityManager): JsonResponse
    {
        $notification = $entityManager->getRepository(Notification::class)->find($id);
        
        if (!$notification || $notification->getUtilisateur() !== $this->getUser()) {
            return new JsonResponse(['success' => false]);
        }

        $notification->setLu(true);
        $entityManager->flush();

        return new JsonResponse(['success' => true]);
    }

    // idem
    #[Route('/marquer-toutes-lues', name: 'notifications_marquer_toutes_lues', methods: ['POST'])]
    public function marquerToutesLues(EntityManagerInterface $entityManager): JsonResponse
    {
        $user = $this->getUser();
        
        if (!$user) {
            return new JsonResponse(['success' => false]);
        }

        $count = $entityManager->getRepository(Notification::class)
            ->markAllAsReadByUser($user);

        return new JsonResponse(['success' => true, 'count' => $count]);
    }

    // Pour les notifications non lues, lister le nombre
    #[Route('/api/count', name: 'notifications_api_count')]
    public function apiCount(EntityManagerInterface $entityManager): JsonResponse
    {
        $user = $this->getUser();
        
        if (!$user) {
            return new JsonResponse(['count' => 0]);
        }

        $count = $entityManager->getRepository(Notification::class)
            ->countUnreadByUser($user);

        return new JsonResponse(['count' => $count]);
    }
}