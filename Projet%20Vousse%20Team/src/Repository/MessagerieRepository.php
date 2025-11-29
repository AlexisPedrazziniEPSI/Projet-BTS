<?php
// filepath: src/Repository/MessagerieRepository.php

namespace App\Repository;

use App\Entity\Messagerie;
use App\Entity\User;
use Doctrine\Bundle\DoctrineBundle\Repository\ServiceEntityRepository;
use Doctrine\Persistence\ManagerRegistry;

class MessagerieRepository extends ServiceEntityRepository
{
    public function __construct(ManagerRegistry $registry)
    {
        parent::__construct($registry, Messagerie::class);
    }

    public function countUnreadMessages(User $user): int
    {
        try {
            return $this->createQueryBuilder('m')
                ->select('COUNT(m.id)')
                ->where('m.destinataire = :user')
                ->andWhere('m.lu = false')
                ->setParameter('user', $user)
                ->getQuery()
                ->getSingleScalarResult();
        } catch (\Exception $e) {
            return 0;
        }
    }

    // récupère les messages d'une conversation entre deux utilisateurs
    public function findConversationMessagesWithUsers(User $user, User $contact, int $limit = 50): array
    {
        try {
            return $this->createQueryBuilder('m')
                ->addSelect('expediteur')
                ->addSelect('destinataire')
                ->leftJoin('m.expediteur', 'expediteur')
                ->leftJoin('m.destinataire', 'destinataire')
                ->where('
                    (m.expediteur = :user AND m.destinataire = :contact) OR 
                    (m.expediteur = :contact AND m.destinataire = :user)
                ')
                ->setParameter('user', $user)
                ->setParameter('contact', $contact)
                ->orderBy('m.dateEnvoi', 'DESC')
                ->setMaxResults($limit)
                ->getQuery()
                ->getResult();
        } catch (\Exception $e) {
            return [];
        }
    }

    // récupère les conversations de l'utilisateur pour les afficher dans la messagerie
    public function findConversationsByUserWithContact(User $user): array
    {
        $conn = $this->getEntityManager()->getConnection();
        $sql = <<<SQL
            SELECT 
                CASE 
                    WHEN m.expediteur_id = :userId THEN m.destinataire_id
                    ELSE m.expediteur_id
                END AS contact_id,
                MAX(m.date_envoi) AS derniere_date,
                COUNT(CASE WHEN m.destinataire_id = :userId AND m.lu = 0 THEN 1 END) AS messages_non_lus,
                u.email AS contact_email
            FROM messagerie m
            JOIN user u ON u.id = (
                CASE 
                    WHEN m.expediteur_id = :userId THEN m.destinataire_id
                    ELSE m.expediteur_id
                END
            )
            WHERE m.expediteur_id = :userId OR m.destinataire_id = :userId
            GROUP BY contact_id, u.email
            ORDER BY derniere_date DESC
        SQL;

        return $conn->executeQuery($sql, ['userId' => $user->getId()])->fetchAllAssociative();
    }

    // récupère les messages d'une conversation entre deux utilisateurs
    public function findConversationMessages(User $user, User $contact, int $limit = 50): array
    {
        try {
            return $this->createQueryBuilder('m')
                ->where('
                    (m.expediteur = :user AND m.destinataire = :contact) OR 
                    (m.expediteur = :contact AND m.destinataire = :user)
                ')
                ->setParameter('user', $user)
                ->setParameter('contact', $contact)
                ->orderBy('m.dateEnvoi', 'DESC')
                ->setMaxResults($limit)
                ->getQuery()
                ->getResult();
        } catch (\Exception $e) {
            return [];
        }
    }

    public function markAsRead(User $user, User $contact): int
    {
        try {
            return $this->createQueryBuilder('m')
                ->update()
                ->set('m.lu', 'true')
                ->where('m.destinataire = :user AND m.expediteur = :contact AND m.lu = false')
                ->setParameter('user', $user)
                ->setParameter('contact', $contact)
                ->getQuery()
                ->execute();
        } catch (\Exception $e) {
            return 0;
        }
    }
}