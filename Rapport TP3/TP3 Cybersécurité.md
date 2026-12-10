# TP3 Cybersécurité

## 1 Hachage - Exploit

### Trouver la Base de Données
![Trouvé chemin BD](image.png)

![Fichier de la BD](image-1.png)





### Trouver le mot de passe des utilisateurs
![BD ouvert dans Datagrip](image-2.png)
![BD des mot de passe](image-7.png)


##### Mot de passe Bob
![MDPBob](image-4.png)

##### Mot de passe Justin Trudeau
![MPD JustinTrudeau](image-5.png)

##### Mot de passe Mark Carney
![MPD MarkCarney](image-6.png)

Crack Les mot de passe sans sel - à l'aide de Crackstation


#### 1.1 Hachage - Correctif
![Code pour BCrypt](image-15.png)

![Enlever MD5](image-1.png)

![App fonctionne toujours](image-2.png)

![Code du hachage avec BCrypt](image-12.png)

## 2. Chiffrement - Exploit

![NAS chiffrés dans la BD](image-8.png)

##### Table de traduction

| Chiffre | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 |
|---|---|---|---|---|---|---|---|---|---|
| **Lettre** | b | d | f | h | j | l | n | p | r |

##### NAS déchiffrés

| Nom | NAS chiffré | NAS déchiffré |
|---|---|---|
| Bob | `bdfhjlnpr` | 123456789 |
| Justin Trudeau | `bbbbbbbbb` | 111111111 |
| Stephen Harper | `bdfhjlbdf` | 123456123 |
| Paul Martin | `hjlhjlhlj` | 456456465 |
| Jean Chrétien | `rpnrpnrpn` | 987987987 |
| Kim Campbell | `bdfbdfbdf` | 123123123 |
| Mark Carney | `lllrrrlll` | 666999666 |


#### 2.1 Chiffrement - Correctif

##### Clé AES
![Générer la clé](image-9.png)

![Créer la variable d'environnement](image-10.png)

![Variable d'environnement NAS_AES_KEY](image-11.png)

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



### Exploit - Injection escuelle (SQL)
 Application vulnérabe au Injection SQL
 ![Apostrophe Connxion](image-20.png)

 ![Ajouter Utilisateur](image-21.png)
 ![Pirate ajouter](image-22.png)

Changer Mot de passe Jutin Trudeau
Le mot de passe est "hacked"
![Preuve](image-25.png)
![MOD Moifié Justin Trudeau](image-23.png)
Preuve

![Preuv MPD Modifié](image-24.png)

 Mot de passe doit rester Encypter
 ![Encypted Password](image-26.png)
