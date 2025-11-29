<?php

namespace App\Service;

use App\Entity\Notification;
use App\Entity\User;
use App\Entity\OffreCovoiturage;
use Doctrine\ORM\EntityManagerInterface;

class NotificationService
{
    public function __construct(
        private EntityManagerInterface $entityManager
    ) {}

    // Crée une notification pour nouveau message
    public function creerNotificationMessage(User $destinataire, User $expediteur): void
    {
        $notification = new Notification();
        $notification->setUtilisateur($destinataire);
        $notification->setTitre('Nouveau message');
        $notification->setMessage('Message de ' . $expediteur->getEmail());
        $notification->setType('message');
        $notification->setLien('/messagerie/conversation/' . $expediteur->getId());

        $this->entityManager->persist($notification);
        $this->entityManager->flush();
    }

    // Crée une notification pour nouveau passager dans covoiturage
    public function creerNotificationCovoiturage(User $destinataire, User $passager, OffreCovoiturage $offre): void
    {
        $notification = new Notification();
        $notification->setUtilisateur($destinataire);
        $notification->setTitre('Nouveau passager');
        $notification->setMessage($passager->getEmail() . ' a rejoint votre covoiturage');
        $notification->setType('covoiturage');
        $notification->setLien('/Planning/' . $offre->getIdPlannification() . '/OffreCoVoiturage/' . $offre->getId());
        $notification->setOffreCovoiturageId($offre->getId());

        $this->entityManager->persist($notification);
        $this->entityManager->flush();
    }
}