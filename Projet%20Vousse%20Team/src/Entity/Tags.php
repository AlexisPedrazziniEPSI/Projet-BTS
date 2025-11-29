<?php

namespace App\Entity;

use App\Repository\TagsRepository;
use Doctrine\Common\Collections\ArrayCollection;
use Doctrine\Common\Collections\Collection;
use Doctrine\ORM\Mapping as ORM;

#[ORM\Entity(repositoryClass: TagsRepository::class)]
class Tags
{
    #[ORM\Id]
    #[ORM\GeneratedValue]
    #[ORM\Column]
    private ?int $id = null;

    /**
     * @var Collection<int, OffreCovoiturage>
     */
    #[ORM\ManyToMany(targetEntity: OffreCovoiturage::class, inversedBy: 'tags')]
    private Collection $offreCoVoiturage;

    #[ORM\Column(length: 255)]
    private ?string $nom = null;

    public function __construct()
    {
        $this->offreCoVoiturage = new ArrayCollection();
    }

    public function getId(): ?int
    {
        return $this->id;
    }

    /**
     * @return Collection<int, OffreCovoiturage>
     */
    public function getOffreCoVoiturage(): Collection
    {
        return $this->offreCoVoiturage;
    }

    public function addOffreCoVoiturage(OffreCovoiturage $offreCoVoiturage): static
    {
        if (!$this->offreCoVoiturage->contains($offreCoVoiturage)) {
            $this->offreCoVoiturage->add($offreCoVoiturage);
        }

        return $this;
    }

    public function removeOffreCoVoiturage(OffreCovoiturage $offreCoVoiturage): static
    {
        $this->offreCoVoiturage->removeElement($offreCoVoiturage);

        return $this;
    }

    public function getNom(): ?string
    {
        return $this->nom;
    }

    public function setNom(string $nom): static
    {
        $this->nom = $nom;

        return $this;
    }

    public function __toString(): string
    {
        return $this->nom ?? '';
    }
}
