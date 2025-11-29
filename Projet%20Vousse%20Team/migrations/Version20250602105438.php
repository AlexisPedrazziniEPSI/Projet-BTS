<?php

declare(strict_types=1);

namespace DoctrineMigrations;

use Doctrine\DBAL\Schema\Schema;
use Doctrine\Migrations\AbstractMigration;

/**
 * Auto-generated Migration: Please modify to your needs!
 */
final class Version20250602105438 extends AbstractMigration
{
    public function getDescription(): string
    {
        return '';
    }

    public function up(Schema $schema): void
    {
        // this up() migration is auto-generated, please modify it to your needs
        $this->addSql('CREATE TABLE offre_covoiturage (id INT AUTO_INCREMENT NOT NULL, user_id_id INT NOT NULL, lieu_de_rendez_vous VARCHAR(255) NOT NULL, nombre_de_places INT NOT NULL, prix DOUBLE PRECISION NOT NULL, vehicule VARCHAR(255) NOT NULL, INDEX IDX_63EE14A99D86650F (user_id_id), PRIMARY KEY(id)) DEFAULT CHARACTER SET utf8mb4 COLLATE `utf8mb4_unicode_ci` ENGINE = InnoDB');
        $this->addSql('CREATE TABLE offre_covoiturage_user (offre_covoiturage_id INT NOT NULL, user_id INT NOT NULL, INDEX IDX_9F565EB3D9F4BB96 (offre_covoiturage_id), INDEX IDX_9F565EB3A76ED395 (user_id), PRIMARY KEY(offre_covoiturage_id, user_id)) DEFAULT CHARACTER SET utf8mb4 COLLATE `utf8mb4_unicode_ci` ENGINE = InnoDB');
        $this->addSql('CREATE TABLE tags (id INT AUTO_INCREMENT NOT NULL, PRIMARY KEY(id)) DEFAULT CHARACTER SET utf8mb4 COLLATE `utf8mb4_unicode_ci` ENGINE = InnoDB');
        $this->addSql('CREATE TABLE tags_offre_covoiturage (tags_id INT NOT NULL, offre_covoiturage_id INT NOT NULL, INDEX IDX_3ED52E078D7B4FB4 (tags_id), INDEX IDX_3ED52E07D9F4BB96 (offre_covoiturage_id), PRIMARY KEY(tags_id, offre_covoiturage_id)) DEFAULT CHARACTER SET utf8mb4 COLLATE `utf8mb4_unicode_ci` ENGINE = InnoDB');
        $this->addSql('CREATE TABLE messenger_messages (id BIGINT AUTO_INCREMENT NOT NULL, body LONGTEXT NOT NULL, headers LONGTEXT NOT NULL, queue_name VARCHAR(190) NOT NULL, created_at DATETIME NOT NULL COMMENT \'(DC2Type:datetime_immutable)\', available_at DATETIME NOT NULL COMMENT \'(DC2Type:datetime_immutable)\', delivered_at DATETIME DEFAULT NULL COMMENT \'(DC2Type:datetime_immutable)\', INDEX IDX_75EA56E0FB7336F0 (queue_name), INDEX IDX_75EA56E0E3BD61CE (available_at), INDEX IDX_75EA56E016BA31DB (delivered_at), PRIMARY KEY(id)) DEFAULT CHARACTER SET utf8mb4 COLLATE `utf8mb4_unicode_ci` ENGINE = InnoDB');
        $this->addSql('ALTER TABLE offre_covoiturage ADD CONSTRAINT FK_63EE14A99D86650F FOREIGN KEY (user_id_id) REFERENCES user (id)');
        $this->addSql('ALTER TABLE offre_covoiturage_user ADD CONSTRAINT FK_9F565EB3D9F4BB96 FOREIGN KEY (offre_covoiturage_id) REFERENCES offre_covoiturage (id) ON DELETE CASCADE');
        $this->addSql('ALTER TABLE offre_covoiturage_user ADD CONSTRAINT FK_9F565EB3A76ED395 FOREIGN KEY (user_id) REFERENCES user (id) ON DELETE CASCADE');
        $this->addSql('ALTER TABLE tags_offre_covoiturage ADD CONSTRAINT FK_3ED52E078D7B4FB4 FOREIGN KEY (tags_id) REFERENCES tags (id) ON DELETE CASCADE');
        $this->addSql('ALTER TABLE tags_offre_covoiturage ADD CONSTRAINT FK_3ED52E07D9F4BB96 FOREIGN KEY (offre_covoiturage_id) REFERENCES offre_covoiturage (id) ON DELETE CASCADE');
    }

    public function down(Schema $schema): void
    {
        // this down() migration is auto-generated, please modify it to your needs
        $this->addSql('ALTER TABLE offre_covoiturage DROP FOREIGN KEY FK_63EE14A99D86650F');
        $this->addSql('ALTER TABLE offre_covoiturage_user DROP FOREIGN KEY FK_9F565EB3D9F4BB96');
        $this->addSql('ALTER TABLE offre_covoiturage_user DROP FOREIGN KEY FK_9F565EB3A76ED395');
        $this->addSql('ALTER TABLE tags_offre_covoiturage DROP FOREIGN KEY FK_3ED52E078D7B4FB4');
        $this->addSql('ALTER TABLE tags_offre_covoiturage DROP FOREIGN KEY FK_3ED52E07D9F4BB96');
        $this->addSql('DROP TABLE offre_covoiturage');
        $this->addSql('DROP TABLE offre_covoiturage_user');
        $this->addSql('DROP TABLE tags');
        $this->addSql('DROP TABLE tags_offre_covoiturage');
        $this->addSql('DROP TABLE messenger_messages');
    }
}
