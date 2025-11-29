<?php

namespace App\Entity;

use App\Repository\OffreCovoiturageRepository;
use Doctrine\Common\Collections\ArrayCollection;
use Doctrine\Common\Collections\Collection;
use Doctrine\ORM\Mapping as ORM;

#[ORM\Entity(repositoryClass: OffreCovoiturageRepository::class)]
class OffreCovoiturage
{
    #[ORM\Id]
    #[ORM\GeneratedValue]
    #[ORM\Column]
    private ?int $id = null;

    #[ORM\ManyToOne(inversedBy: 'offresCreees')]
    #[ORM\JoinColumn(nullable: false)]
    private ?User $userID = null;

    /**
     * @var Collection<int, User>
     */
    #[ORM\ManyToMany(targetEntity: User::class, inversedBy: 'offresCommePassager')]
    private Collection $passagers;

    #[ORM\Column(length: 255)]
    private ?string $lieuDeRendezVous = null;

    #[ORM\Column]
    private ?int $nombreDePlaces = null;

    #[ORM\Column]
    private ?float $prix = null;

    #[ORM\Column(length: 255)]
    private ?string $vehicule = null;

    /**
     * @var Collection<int, Tags>
     */
    #[ORM\ManyToMany(targetEntity: Tags::class, mappedBy: 'offreCoVoiturage')]
    private Collection $tags;

    #[ORM\Column]
    private ?int $id_Plannification = null;

    #[ORM\Column(type: 'boolean')]
    private bool $complet = false;

    public function __construct()
    {
        $this->passagers = new ArrayCollection();
        $this->tags = new ArrayCollection();
    }

    public function getId(): ?int
    {
        return $this->id;
    }

    public function getUserID(): ?User
    {
        return $this->userID;
    }

    public function setUserID(?User $userID): static
    {
        $this->userID = $userID;

        return $this;
    }

    /**
     * @return Collection<int, User>
     */
    public function getPassagers(): Collection
    {
        return $this->passagers;
    }

    public function addPassager(User $passager): static
    {
        if (!$this->passagers->contains($passager)) {
            $this->passagers->add($passager);
        }

        return $this;
    }

    public function removePassager(User $passager): static
    {
        $this->passagers->removeElement($passager);

        return $this;
    }

    public function getLieuDeRendezVous(): ?string
    {
        return $this->lieuDeRendezVous;
    }

    public function setLieuDeRendezVous(string $lieuDeRendezVous): static
    {
        $this->lieuDeRendezVous = $lieuDeRendezVous;

        return $this;
    }

    public function getNombreDePlaces(): ?int
    {
        return $this->nombreDePlaces;
    }

    public function setNombreDePlaces(int $nombreDePlaces): static
    {
        $this->nombreDePlaces = $nombreDePlaces;

        return $this;
    }

    public function getPrix(): ?float
    {
        return $this->prix;
    }

    public function setPrix(float $prix): static
    {
        $this->prix = $prix;

        return $this;
    }

    public function getVehicule(): ?string
    {
        return $this->vehicule;
    }

    public function setVehicule(string $vehicule): static
    {
        $this->vehicule = $vehicule;

        return $this;
    }

    /**
     * @return Collection<int, Tags>
     */
    public function getTags(): Collection
    {
        return $this->tags;
    }

    public function addTag(Tags $tag): static
    {
        if (!$this->tags->contains($tag)) {
            $this->tags->add($tag);
            $tag->addOffreCoVoiturage($this);
        }

        return $this;
    }

    public function removeTag(Tags $tag): static
    {
        if ($this->tags->removeElement($tag)) {
            $tag->removeOffreCoVoiturage($this);
        }

        return $this;
    }

    public function getIdPlannification(): ?int
    {
        return $this->id_Plannification;
    }

    public function setIdPlannification(int $id_Plannification): static
    {
        $this->id_Plannification = $id_Plannification;

        return $this;
    }

    public function isComplet(): bool
    {
        return $this->complet;
    }

    public function setComplet(bool $complet): static
    {
        $this->complet = $complet;

        return $this;
    }

    /**
     * Retourne les noms des tags sous forme de tableau
     */
    public function getTagNames(): array
    {
        $names = [];
        foreach ($this->tags as $tag) {
            $names[] = $tag->getNom();
        }
        return $names;
    }

    /**
     * Vérifie si l'offre a encore des places disponibles
     */
    public function hasPlacesDisponibles(): bool
    {
        return $this->passagers->count() < $this->nombreDePlaces;
    }

    /**
     * Retourne le nombre de places restantes
     */
    public function getNombrePlacesRestantes(): int
    {
        return max(0, $this->nombreDePlaces - $this->passagers->count());
    }
}