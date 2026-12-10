# Rapport TP3 de Cybersécurité

Dépôt : [github.com/3nzo07/TP3-CyberS-curit-](https://github.com/3nzo07/TP3-CyberS-curit-)

## Attaque 1 : BD fuitée et mots de passe

1. Trouver la base de données : le fichier `cyber.db` se trouve dans `C:\data\data`.
   ![Chemin de la BD](image.png)

   ![Fichier de la BD](image-1.png)

2. Ouvrir la base de données dans DataGrip et repérer la table `MUtilisateur`.
   ![BD ouverte dans DataGrip](image-2.png)

   ![Table des mots de passe](image-7.png)

3. Récupérer les mots de passe hachés des utilisateurs.
   - Bob : ![Mot de passe de Bob](image-4.png)
   - Justin Trudeau : ![Mot de passe de Justin Trudeau](image-5.png)
   - Mark Carney : ![Mot de passe de Mark Carney](image-6.png)

4. Retrouver les mots de passe en clair avec CrackStation. Les hachages ne sont pas salés, donc ils sont reconnus directement.

### Correctif implanté

Le hachage MD5 a été remplacé par **BCrypt** (classe `Hachage`, méthode `HacherMotDePasse`). BCrypt génère un sel aléatoire pour chaque mot de passe et utilise un facteur de coût, ce qui rend les attaques par table précalculée inefficaces. La vérification passe par `Hachage.VerifierMotDePasse`, y compris à la connexion dans `Program.cs`. L'ancien code MD5 a été commenté et n'est plus utilisé.

Commits :
- [893f1f8](https://github.com/3nzo07/TP3-CyberS-curit-/commit/893f1f8) : Correctif 1 (BCrypt)
- [a7b08b5](https://github.com/3nzo07/TP3-CyberS-curit-/commit/a7b08b5) : mise à jour du rapport

![Code pour BCrypt](image-15.png)

![Retrait de MD5](image-1.png)  <!-- À VÉRIFIER : cette image montre le dossier de la BD, pas le retrait de MD5 -->



![L'application fonctionne toujours](image-2.png)

![Code du hachage avec BCrypt](image-12.png)

### Preuve que l'attaque ne fonctionne plus

Les nouveaux hachages BCrypt, salés individuellement, ne sont plus reconnus par CrackStation comme les anciens hachages MD5 sans sel.

## Attaque 2 : BD fuitée et chiffrement

1. Ouvrir la base de données : les numéros d'assurance sociale (NAS) sont stockés chiffrés dans la table `MUtilisateur`.
   ![NAS chiffrés dans la BD](image-8.png)

2. Déchiffrer les NAS avec la table de traduction. Le chiffrement original remplaçait chaque chiffre par une lettre :

   | Chiffre | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 |
   |---|---|---|---|---|---|---|---|---|---|
   | **Lettre** | b | d | f | h | j | l | n | p | r |

3. Appliquer la table à chaque NAS :

   | Nom | NAS chiffré | NAS déchiffré |
   |---|---|---|
   | Bob | `bdfhjlnpr` | 123456789 |
   | Justin Trudeau | `bbbbbbbbb` | 111111111 |
   | Stephen Harper | `bdfhjlbdf` | 123456123 |
   | Paul Martin | `hjlhjlhlj` | 456456465 |
   | Jean Chrétien | `rpnrpnrpn` | 987987987 |
   | Kim Campbell | `bdfbdfbdf` | 123123123 |
   | Mark Carney | `lllrrrlll` | 666999666 |

### Correctif implanté

Le chiffrement par substitution a été remplacé par **AES-256 en mode CBC** (classe `DonneesSecurite`, méthodes `Encrypter` et `Decrypter`). Un nouvel IV aléatoire est généré à chaque chiffrement et placé au début du texte chiffré. Le résultat est encodé en Base64.

Commits :
- [a6a4fb1](https://github.com/3nzo07/TP3-CyberS-curit-/commit/a6a4fb1) : Correctif Chiffrement terminé (AES, lecture de la clé dans la variable d'environnement)
- [d2ae779](https://github.com/3nzo07/TP3-CyberS-curit-/commit/d2ae779) : Hardcode CLÉ (voir la note ci-dessous)

#### Où est stockée la clé et pourquoi

La clé AES de 32 octets est prévue pour être lue dans la variable d'environnement utilisateur `NAS_AES_KEY`, par la méthode `ObtenirCle`. Elle n'est donc pas dans le code source ni dans la base de données, ce qui empêche un attaquant qui obtient la BD ou le code de déchiffrer les NAS.

![Génération de la clé](image-9.png)

![Création de la variable d'environnement](image-10.png)

![Variable d'environnement NAS_AES_KEY](image-11.png)

**Note :** dans le commit [d2ae779](https://github.com/3nzo07/TP3-CyberS-curit-/commit/d2ae779), la clé a été écrite en dur dans `DonneesSecurite.cs` pour éviter les erreurs lors d'un changement de poste. Cette solution est temporaire : une clé dans le code source n'offre pas la protection voulue. Il faut restaurer la lecture de la variable d'environnement.

##### Code AES

![Code ObtenirCle](image-13.png)

![Code Encrypter et Decrypter](image-14.png)

##### BD après le correctif

![NAS chiffrés avec AES dans la BD](image-15.png)

##### Décompilation de la version corrigée

![Encrypter décompilé](image-16.png)

![Decrypter décompilé](image-17.png)

![ObtenirCle décompilé](image-18.png)

![ObtenirCle décompilé](image-19.png)

### Preuve que l'attaque ne fonctionne plus

Les NAS dans la base de données ne sont plus des chaînes de lettres de la forme `bdfhjlnpr` : ils sont chiffrés en AES et ne peuvent pas être déchiffrés avec la table de traduction. Les versions décompilées montrent le code de chiffrement et de récupération de la clé ; la clé elle-même n'est pas dans le code, sauf dans la version temporaire décrite plus haut.

## Attaque 3 : Injection SQL (version originale)

1. Se connecter avec un nom contenant une apostrophe pour provoquer une erreur SQL.
   ![Apostrophe dans la connexion](image-20.png)

2. Injecter une requête complète dans le champ du nom d'utilisateur pour ajouter un compte pirate.
   ![Ajout d'un utilisateur](image-21.png)

   ![Pirate ajouté](image-22.png)

3. Modifier le mot de passe de Justin Trudeau. Le nouveau mot de passe est « hacked ».
   ![Preuve de l'injection](image-25.png)

   ![Mot de passe de Justin Trudeau modifié](image-23.png)

   ![Mot de passe modifié](image-24.png)

4. Constater que le mot de passe reste chiffré dans la BD.
   ![Mot de passe chiffré](image-26.png)

### Correctif implanté

Les requêtes SQL n'utilisent plus la concaténation de texte. Chaque valeur fournie par l'utilisateur est transmise comme **paramètre** (`@nom`, `@mdp`, `@nas`) avec `Parameters.AddWithValue`. Les caractères spéciaux comme `'` et `--` sont alors traités comme du texte et non comme du SQL. Les fonctions touchées sont `BDCreerUtilisateur`, `BDRevenusPour` et `BDUtilisateurParSonNom`.

Commit :
- [078cc10](https://github.com/3nzo07/TP3-CyberS-curit-/commit/078cc10) : Injection SQL exploit et correctif

![Requête paramétrée pour BDRevenusPour](image-27.png)

![Requête paramétrée pour BDUtilisateurParSonNom](image-28.png)

### Preuve que l'attaque ne fonctionne plus

1. Avant le correctif, l'injection provoque une erreur SQL, ce qui prouve la vulnérabilité.
   ![Erreur SQL avant le correctif](image-29.png)

2. Après le correctif, la même entrée est traitée comme un simple nom : aucune erreur, et la connexion échoue.
   ![Aucune erreur après le correctif](image-30.png)

3. La liste des utilisateurs est affichée. <!-- À VÉRIFIER : confirmer que le compte PIRATE n'y apparaît pas -->
   ![Liste des utilisateurs sans le pirate](image-31.png)
