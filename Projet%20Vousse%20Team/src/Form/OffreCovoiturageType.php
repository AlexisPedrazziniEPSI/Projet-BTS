<?php

namespace App\Form;

use App\Entity\OffreCovoiturage;
use App\Entity\Tags;
use App\Entity\User;
use Symfony\Bridge\Doctrine\Form\Type\EntityType;
use Symfony\Component\Form\AbstractType;
use Symfony\Component\Form\Extension\Core\Type\HiddenType;
use Symfony\Component\Form\Extension\Core\Type\SubmitType;
use Symfony\Component\Form\FormBuilderInterface;
use Symfony\Component\OptionsResolver\OptionsResolver;

class OffreCovoiturageType extends AbstractType
{
    public function buildForm(FormBuilderInterface $builder, array $options): void
    {
        $builder
            ->add('lieuDeRendezVous')
            ->add('nombreDePlaces')
            ->add('prix')
            ->add('vehicule')
            ->add('id_Plannification', HiddenType::class)
            ->add('userID', EntityType::class, [
                'class' => User::class,
                'choice_label' => 'id',
                'attr' => ['class' => 'd-none'],
                'label_attr' => ['class' => 'd-none'],
                'required' => false,
            ])
            ->add('passagers', EntityType::class, [
                'class' => User::class,
                'choice_label' => 'id',
                'multiple' => true,
                'attr' => ['class' => 'd-none'],
                'label_attr' => ['class' => 'd-none'],
                'required' => false,
            ])
            ->add('tags', EntityType::class, [
                'class' => Tags::class,
                'choice_label' => 'nom',
                'multiple' => true,
            ])
            ->add('submit', SubmitType::class, [
                'label' => 'Créer l\'offre'
            ])
        ;
    }

    public function configureOptions(OptionsResolver $resolver): void
    {
        $resolver->setDefaults([
            'data_class' => OffreCovoiturage::class,
        ]);
    }
}
