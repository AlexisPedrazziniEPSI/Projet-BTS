<?php
// filepath: src/Repository/NotificationRepository.php

namespace App\Repository;

use App\Entity\Notification;
use App\Entity\User;
use Doctrine\Bundle\DoctrineBundle\Repository\ServiceEntityRepository;
use Doctrine\Persistence\ManagerRegistry;

class NotificationRepository extends ServiceEntityRepository
{
    public function __construct(ManagerRegistry $registry)
    {
        parent::__construct($registry, Notification::class);
    }

    // Compte les notifications non lues pour un utilisateur
    public function countUnreadByUser(User $user): int
    {
        try {
            return $this->createQueryBuilder('n')
                ->select('COUNT(n.id)')
                ->where('n.utilisateur = :user')
                ->andWhere('n.lu = false')
                ->setParameter('user', $user)
                ->getQuery()
                ->getSingleScalarResult();
        } catch (\Exception $e) {
            return 0;
        }
    }

    // Marque toutes les notifications comme lues pour un utilisateur
    public function markAllAsReadByUser(User $user): int
    {
        try {
            return $this->createQueryBuilder('n')
                ->update()
                ->set('n.lu', 'true')
                ->where('n.utilisateur = :user AND n.lu = false')
                ->setParameter('user', $user)
                ->getQuery()
                ->execute();
        } catch (\Exception $e) {
            return 0;
        }
    }
}