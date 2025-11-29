<?php

namespace App\Entity;

use App\Repository\UserRepository;
use Doctrine\Common\Collections\ArrayCollection;
use Doctrine\Common\Collections\Collection;
use Doctrine\ORM\Mapping as ORM;
use Symfony\Component\Security\Core\User\PasswordAuthenticatedUserInterface;
use Symfony\Component\Security\Core\User\UserInterface;

#[ORM\Entity(repositoryClass: UserRepository::class)]
#[ORM\UniqueConstraint(name: 'UNIQ_IDENTIFIER_EMAIL', fields: ['email'])]
class User implements UserInterface, PasswordAuthenticatedUserInterface
{
    #[ORM\Id]
    #[ORM\GeneratedValue]
    #[ORM\Column]
    private ?int $id = null;

    #[ORM\Column(length: 180)]
    private ?string $email = null;

    /**
     * @var list<string> The user roles
     */
    #[ORM\Column]
    private array $roles = [];

    /**
     * @var string The hashed password
     */
    #[ORM\Column]
    private ?string $password = null;

    #[ORM\OneToOne(mappedBy: 'UserID', cascade: ['persist', 'remove'])]
    private ?UserData $userData = null;

    #[ORM\OneToMany(targetEntity: OffreCovoiturage::class, mappedBy: 'userID', orphanRemoval: true)]
    private Collection $offresCreees;

    #[ORM\ManyToMany(targetEntity: OffreCovoiturage::class, mappedBy: 'passagers')]
    private Collection $offresCommePassager;

    public function __construct()
    {
        $this->offresCreees = new ArrayCollection();
        $this->offresCommePassager = new ArrayCollection();
    }

    public function getId(): ?int
    {
        return $this->id;
    }

    public function getEmail(): ?string
    {
        return $this->email;
    }

    public function setEmail(string $email): static
    {
        $this->email = $email;

        return $this;
    }

    /**
     * A visual identifier that represents this user.
     *
     * @see UserInterface
     */
    public function getUserIdentifier(): string
    {
        return (string) $this->email;
    }

    /**
     * @see UserInterface
     *
     * @return list<string>
     */
    public function getRoles(): array
    {
        $roles = $this->roles;
        // guarantee every user at least has ROLE_USER
        $roles[] = 'ROLE_USER';

        return array_unique($roles);
    }

    /**
     * @param list<string> $roles
     */
    public function setRoles(array $roles): static
    {
        $this->roles = $roles;

        return $this;
    }

    /**
     * @see PasswordAuthenticatedUserInterface
     */
    public function getPassword(): ?string
    {
        return $this->password;
    }

    public function setPassword(string $password): static
    {
        $this->password = $password;

        return $this;
    }

    /**
     * @see UserInterface
     */
    public function eraseCredentials(): void
    {
        // If you store any temporary, sensitive data on the user, clear it here
        // $this->plainPassword = null;
    }

    public function getUserData(): ?UserData
    {
        return $this->userData;
    }

    public function setUserData(UserData $userData): static
    {
        // set the owning side of the relation if necessary
        if ($userData->getUserID() !== $this) {
            $userData->setUserID($this);
        }

        $this->userData = $userData;

        return $this;
    }

    /**
     * @return Collection<int, OffreCovoiturage>
     */
    public function getOffresCreees(): Collection
    {
        return $this->offresCreees;
    }

    public function addOffreCreee(OffreCovoiturage $offreCovoiturage): static
    {
        if (!$this->offresCreees->contains($offreCovoiturage)) {
            $this->offresCreees->add($offreCovoiturage);
            $offreCovoiturage->setUserID($this);
        }

        return $this;
    }

    public function removeOffreCreee(OffreCovoiturage $offreCovoiturage): static
    {
        if ($this->offresCreees->removeElement($offreCovoiturage)) {
            // set the owning side to null (unless already changed)
            if ($offreCovoiturage->getUserID() === $this) {
                $offreCovoiturage->setUserID(null);
            }
        }

        return $this;
    }

    public function getOffresCommePassager(): Collection
    {
        return $this->offresCommePassager;
    }

    public function addOffreCommePassager(OffreCovoiturage $offreCovoiturage): static
    {
        if (!$this->offresCommePassager->contains($offreCovoiturage)) {
            $this->offresCommePassager->add($offreCovoiturage);
            $offreCovoiturage->addPassager($this);
        }

        return $this;
    }

    public function removeOffreCommePassager(OffreCovoiturage $offreCovoiturage): static
    {
        if ($this->offresCommePassager->removeElement($offreCovoiturage)) {
            $offreCovoiturage->removePassager($this);
        }

        return $this;
    }

    public function getToutesLesOffres(): Collection
    {
        $toutes = new ArrayCollection();
        
        foreach ($this->offresCreees as $offre) {
            $toutes->add($offre);
        }
        
        foreach ($this->offresCommePassager as $offre) {
            if (!$toutes->contains($offre)) {
                $toutes->add($offre);
            }
        }
        
        return $toutes;
    }
}