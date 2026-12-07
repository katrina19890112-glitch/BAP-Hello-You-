VAR comfort = 3
EXTERNAL ImageAnimation(amount)
EXTERNAL ServiceAnim(amount)
EXTERNAL AnimPerso(amount)
EXTERNAL Timide(amount)
EXTERNAL TimerStart(amount)
EXTERNAL TimerStop()
EXTERNAL ChangeValue(amount)
EXTERNAL SetComfortThisPNJ(amount)
EXTERNAL HappyPlus()
EXTERNAL SetJaugeMode(amount)
EXTERNAL Boisson(amount)
EXTERNAL ServirBoisson()
EXTERNAL DivideJauge()
EXTERNAL MergeJauge()
EXTERNAL ChangeValue2(amount)
EXTERNAL SetComfortThisPNJ2(amount)
EXTERNAL ChoiceMotion(style, speed, phase)
EXTERNAL ScatterChoices()
EXTERNAL colorier(Corp, R, G, B)
EXTERNAL Simon()
EXTERNAL TimerCV(amount)

~SetJaugeMode(0)
~TimerCV(30)
est bon public, rigole bcp<br>aime bien le rose<br>Aime bien les gens qui n'en disent jamais trop<br>aime les gens sincères #CV: 

~SetComfortThisPNJ(comfort)
~AnimPerso(1)
Excusez moi, j'ai perdu mon journal, est-ce que vous l'auriez vu ? #CHAR:EmoBoy:Sad
Effectivement, tenez il est là ! #CHAR:VOUS:Happy
Merci...#CHAR:EmoBoy:Sad
Dites vous l'avez pas regardé ?#CHAR:EmoBoy:Sad

    *[Dire la vérité]
    ~comfort += 1
    ~ChangeValue(1)
    Oui, désolé, il était par terre et je l'ai ramassé déjà ouvert.#CHAR:VOUS:Happy
    C'est pas grave, j'aime bien votre honnêteté.#CHAR:EmoBoy:Happy
    *[Mentir]
    ~comfort -= 1
    ~ChangeValue(-1)
    Euuuuh nan pourquoi ? Qui ferait ça ?#CHAR:VOUS:Happy
    Je vous ai vu le lire avant d'arriver...#CHAR:EmoBoy:Sad

- Et bien en tout casbienvenue à l'île de Katamari !#CHAR:VOUS:Happy
Ici vous pourrez trouver...#CHAR:VOUS:Happy
...#CHAR:VOUS:Happy
(Il n'a pas l'ai très emballé parce que ce que je dis...)#CHAR:VOUS:Happy
Et si je vous en racontais une bonne ?#CHAR:VOUS:Happy
À vrai dire je ne voulais pas-#CHAR:EmoBoy:Happy
Que penses-tu de ça ?!#CHAR:VOUS:Happy

    *[Faire une blague malgré votre piètre humour]
    ~comfort += 1
    ~ChangeValue(1)
    Qu'est-ce qui est jaune et qui attend ?#CHAR:VOUS:Happy
    Jonathan !#CHAR:VOUS:Happy
    ...#CHAR:EmoBoy:Happy
    c'est#CHAR:EmoBoy:Sad
    LA MEILLEURE BLAGUE QUE J'AI ENTENDU DE MA VIE MDR #CHAR:EmoBoy:Happy
    *[Abandonner la blague  \->]
    ~comfort -= 1
    ~ChangeValue(-1)
    Ok nan elle est pas si drôle que ça...#CHAR:VOUS:Happy
    Ah j'avais quand même envie de l'entendre, toutes les blagues sont bonnes...#CHAR:EmoBoy:Happy

- Okay attendez moi j'en ai une bonne.#CHAR:EmoBoy:Happy
Pourquoi les poissons n'aiment pas Internet ? #CHAR:EmoBoy:Happy
Parce qu'ils ont peur du net.#CHAR:EmoBoy:Happy

    *[Ah, pas mal.]
    *[TROP DROLEEEEEEE!!!!!]
    ~comfort += 2
    ~ChangeValue(2)
    *[Je la connaissais déjà.]
    ~comfort -= 1
    ~ChangeValue(-1)
    { comfort == 0:
        ->pnj1Perdu
    -else:
        ->pnj1PasPerdu
    }
===pnj1Perdu===
    Ah...#CHAR:EmoBoy:Annoyed #FX:Explosion
    ->2emclient

===pnj1PasPerdu===
    Ah...#CHAR:EmoBoy:Annoyed
    
- D'ailleurs en parlant d'Internet vous vous y intéressez ?#CHAR:VOUS:Happy
Parce que moi carrément ?#CHAR:VOUS:Happy
Par exemple.#CHAR:VOUS:Happy
Moi j'ai l'habitude de regarder pleins de vidéos de Notubers, c'est quand même trop sympa quand genre d'un coup sans que tu te rendes compte, d'un coup ton Notuber préféré fait une vidéo sur ton jeu préféré c'est genre CARRÉMENT TROP BIEN !! Parce que dès que je rentre, bonjour monsieur l'ordinateur devant le p'tit goûter c'est la meilleure chose du monde...#CHAR:VOUS:Happy #OVERTALK:
    
    *[\(Continuer sur votre lancée)]
    Et attends, est-ce que je t'ai parlé de mon jeu PRÉFÉRÉ ???#CHAR:VOUS:Happy
    C'est trop bien parce que en fait dans le jeu tu peux genre genre construire des trucs comme je sais pas... DES MAISONS !!!! C'est typiquement le genre de jeu bac à sable comme j'aime bien l'appeler et attends ILS ONT FAIT UNE MISE À JOUR DE FOU ! Ouais le jeu est continuellement en remis à jour et y'a même des fois des DLC payants qui se rajoutent mais pas que...#CHAR:VOUS:Happy
    ->q2
    
    *[\(Revenir à la réalité)]
    ->realite
    
        ===q2===
        *[Continuer alors que tu devrais arrêter]
        ~comfort -= 1
        ~ChangeValue(-1)
            { comfort == 0:
                ->pnj1Perdu2
            -else:
                ->pnj1PasPerdu2
            }
        ===pnj1Perdu2===
            MAIS ATTENDS C'EST PAS ÇA LE PIRE !!!#CHAR:VOUS:Happy #FX:Explosion
            ->2emclient

        ===pnj1PasPerdu2===
            MAIS ATTENDS C'EST PAS ÇA LE PIRE !!!#CHAR:VOUS:Happy
    
        Dans mon jeu devine ce qu'ils ont osé rajouter...#CHAR:VOUS:Happy
        DES LICORNES !!!!#CHAR:VOUS:Happy
        En fait quand j'étais petit, j'étais très fan de licorne, notamment avec ce fameux dessin animé de licornes là c'est quoi déjà... Tu sais genre c'est pas un cheval ni une licorne c'est l'autre là... Et du coup là où je voulais en venir c'est...#CHAR:VOUS:Happy
        Fin bref où j'en étais-je..#CHAR:VOUS:Happy
        ->q3
        
        *[Vraiment arrête de parler mec là c'est chaud]
        ~comfort += 1
        ~ChangeValue(1)
        ->realite

            ===q3===
            *[Continuer]
            ~comfort -= 1
            ~ChangeValue(-1)
            { comfort == 0:
                ->pnj1Perdu3
            -else:
                ->pnj1PasPerdu3
            }
        ===pnj1Perdu3===
            AH MAIS OUIIIIIIIIIIIIIIIIIIIIIII !!!!!!!!!!!#CHAR:VOUS:Happy #FX:Explosion
            ->2emclient

        ===pnj1PasPerdu3===
            AH MAIS OUIIIIIIIIIIIIIIIIIIIIIII !!!!!!!!!!!#CHAR:VOUS:Happy
            Le nouveau chapitre de Fantaisie ultime est sorti AUJOURD'HUI!!! Pour le coup dis-moi si tu es d'accord mais les OST de Fantaisie Ultime sont de très loin les meilleurs, et je sais de quoi je parle. J'ai commencé à faire de la musique parce que il y avait un compositeur que j'adore qui faisait des tutos sur Internet. Donc j'ai commencé à en faire aussi de mon côté et là RÉVÉLATION DE FOU c'est vraiment devenu une passion de fou mais j'ai arrêté hélas.#CHAR:VOUS:Happy
            ->q4
            
            *[ARRÊTEZ DE PARLER]
            ~comfort += 1
            ~ChangeValue(1)
            ->realite
                    
                ===q4===
                *[Continuer]
                ~comfort -= 1
                ~ChangeValue(-1)
                { comfort == 0:
                    ->pnj1Perdu4
                -else:
                    ->pnj1PasPerdu4
                }
                ===pnj1Perdu4===
                En fait, tu sais j'adore les jeux vidéos. Ça me permet d'ignorer tous mes problèmes et genre c'est comme si je me sentais vivant d'une autre manière.#CHAR:VOUS:Happy #FX:Explosion
                    ->2emclient

                ===pnj1PasPerdu4===
                En fait, tu sais j'adore les jeux vidéos. Ça me permet d'ignorer tous mes problèmes et genre c'est comme si je me sentais vivant d'une autre manière.#CHAR:VOUS:Happy #CHAR:VOUS:Happy

                Ça déprimait un peu ma maman avant.#CHAR:VOUS:Happy
                Rien qu'hier j'ai encore acheté trois jeux alors que je sais que j'ai encore des trucs à régler.#CHAR:VOUS:Happy
                Enfin c'est pas pour rien que je fais ce métier mais en vérité je veux juste... tu sais...#CHAR:VOUS:Happy
                ->q5
                
                *[S'il te plaît arrête ou sinon tu risques de le regretter]
                ~comfort += 1
                ~ChangeValue(1)
                ->realite
                
                    ===q5===
                    *[Continuer et subir la conséquence]
                    #CHAR:VOUS:Happy #FX:Explosion
                    ->2emclient
                    
                    *[Stopper]
                    ~comfort += 1
                    ~ChangeValue(1)
                    ->realite
                    
===realite===
Ah, mais qu'est-ce qui m'a pris ! Où en étais-je ?#CHAR:VOUS:Happy
Si !#CHAR:VOUS:Happy
Vous êtes venus ici pour faire quoi en particulier ?#CHAR:VOUS:Happy
Euh...#CHAR:EmoBoy:Annoyed
J'aimerais bien me faire un nouveau look, mais j'aime pas trop en parler avec les gens...#CHAR:EmoBoy:Annoyed

    *[Conseiller de porter du rose]
    ~comfort -= 2
    ~ChangeValue(-2)
    Ah tu voudrais peut-être porter du rose ?#CHAR:VOUS:Happy
    Euh#CHAR:EmoBoy:Annoyed
    J'ai dis que je ne voulais pas en parler...#CHAR:EmoBoy:Annoyed
    *[Ne pas trop en dire]
    ~comfort += 1
    ~ChangeValue(1)
    ...#CHAR:VOUS:Happy
    Mais bref, je sais que tôt ou tard il faudrait que j'en parle à des proches...#CHAR:EmoBoy:Happy
    Vous devez.#CHAR:VOUS:Happy
    Oui c'est vrai, merci#CHAR:VOUS:Happy

- Assez tergiversé, ici vous pouvez retrouver de tout !#CHAR:VOUS:Happy
Coiffeur, magasin de vêtements et tout ce genre de choses !#CHAR:VOUS:Happy
Il faudra que vous vous dirigeriez droit vers ScraperVille !#CHAR:VOUS:Happy
Merci.#CHAR:EmoBoy:Happy
{ comfort > 0:
    ~HappyPlus()
}

~AnimPerso(2)
->2emclient


===2emclient===
~comfort = 3
~SetComfortThisPNJ(comfort)
~SetJaugeMode(0)

page de manuel scolaire#CV: 
~AnimPerso(1)
Salut monsieur de l'accueil ! Tu m'aides à réviser ? #CHAR:Cadum:Normal #ENDOVERTALK:

    *[Non désolé, j'ai la flemme!]
    ~comfort -= 1
    ~ChangeValue(-1)
    Votre supérieur m'a dit que je pouvais #CHAR:Cadum:Normal
    *[Bien sûr!]
    Super! Merci beaucoup monsieur #CHAR:Cadum:Happy

- Posez moi n'importe quelle question de l'éval #CHAR:Cadum:Normal
Je serai y répondre ! Normalement... #CHAR:Cadum:Normal

    *[Quels sont les deux pays qui ont la plus longue frontière internationale commune ?]
    ~comfort += 1
    ~ChangeValue(1)
    C'est simple ! le Canada et les États-Unis ! #CHAR:Cadum:Normal
    *[Vers quelle destination mène la porte 4 ?]
    ~comfort -= 1
    ~ChangeValue(-1)
    Je suis pas sûr que ce soit dans l'éval ça.... #CHAR:Cadum:Normal

- Une deuxième s'il vous plaît monsieur de l'accueil! #CHAR:Cadum:Normal
    
    *[C'est quoi le sens de la vie ?]
    ~comfort -= 1
    ~ChangeValue(-1)
    C'est une interrogation personnelle ?... Je sais pas... #CHAR:Cadum:Normal
    *[Pourquoi la Tour Eiffel grandit en été ?]
    Grâce à la dilatation thermique ! #CHAR:Cadum:Normal

- Vous saviez que la Tour Eiffel gagne jusqu'à 15 centimètres en été ?? #CHAR:Cadum:Normal
C'est fascinant moi je trouve, vous trouvez pas monsieur de l'accueil ? #CHAR:Cadum:Normal
Allez encore une autre s'il vous plaît ! #CHAR:Cadum:Normal

    *[Est-ce que la langue est utile en biométrie ?]
    ~comfort += 1
    ~ChangeValue(1)
    Oui ! l'empreinte linguale est unique à chacun, comme l'empreinte digitale ! #CHAR:Cadum:Normal
    *[Combien de temps la lumière du Soleil met-elle environ pour atteindre la Terre ?]
    ~comfort -= 1
    ~ChangeValue(-1)
    8 minutes et... 20 secondes ? je crois. Mais c'est pas dans le contrôle !! #CHAR:Cadum:Normal
    *[Comment devenir viral sur internet ?]
    ~comfort -= 1
    ~ChangeValue(-1)
    Je sais pas et je m'en fiche ! Moi je veux juste réussir mon éval... #CHAR:Cadum:Normal
    
- Encore encore !! #CHAR:Cadum:Normal
Au moins une dernière monsieur de l'accueil ! #CHAR:Cadum:Normal

    *[Donne-moi la superficie de l'aéroport au centimètre près.]
    ~comfort -= 1
    ~ChangeValue(-1)
    ... Tu m'aides pas là... #CHAR:Cadum:Normal
    *[Comment on appelle la sensation de froid au cerveau lorsque l'on mange une glace ?]
    Ganglioneuralgie sphénopalatine ! Aussi dit gel du cerveau #CHAR:Cadum:Normal
    *[Avec quel pays la France partage-t-elle sa plus longue frontière ?]
    ~comfort -= 1
    ~ChangeValue(-1)
    C'est surprenant, mais c'est le Brésil ! Parcontre... t'es sûr c'est dans le contrôle ça?... #CHAR:Cadum:Normal

- Je crois que je suis prêt pour l'éval !! #CHAR:Cadum:Normal
Merci beaucoup monsieur de l'accueil ! #CHAR:Cadum:Normal
Bonne journée !! #CHAR:Cadum:Normal
{ comfort > 0:
    ~HappyPlus()
}
~AnimPerso(2)

->3emclient

===3emclient===
~comfort = 3
~SetComfortThisPNJ(comfort)
~SetJaugeMode(0)

Le CV de 3em client #CV:
Bonjour cher-#CHAR:VOUS:Happy
~AnimPerso(1)
BONJOUR À TOUS MESDAMES ET MESSIEURS !!! #CHAR:EmoBoy:Happy
Attendez q-#CHAR:VOUS:Happy
Aujourd'hui est un programme spéciale puisque dans cette nouvelle édition, nous aurons un nouveau participant ! #CHAR:EmoBoy:Happy
En quoi ça rend une émission si spéciale...? Il y a forcément au moins un participant-#CHAR:VOUS:Happy
CHUT ET BOUCHE COUSUE ! #CHAR:EmoBoy:Happy
Pour expliquer les règles, vous ferez face à une photo accompagné de questions se basant sur cette même photo. #CHAR:EmoBoy:Happy
Dès qu'une question est posé, faites gaffe au temps imparti ! #CHAR:EmoBoy:Happy
Et au bout de trois erreurs, l'émission s'arrête ! #CHAR:EmoBoy:Happy
Ok mais je-#CHAR:VOUS:Happy
Nous allons sans plus attendre passer à la question une.#CHAR:EmoBoy:Happy
Regardez cette photo.#CHAR:EmoBoy:Happy
Alors à votre avis combien de personnes étaient présentes sur la photo ?#CHAR:EmoBoy:Happy

    *[2]
    ~comfort -= 1
    ~ChangeValue(-1)
    *[3]
    ~comfort -= 1
    ~ChangeValue(-1)
    *[8574569,3]
    ~comfort -= 1
    ~ChangeValue(-1)
    
- MAUVAISE RÉPONSE !!!!!!!!!!!!!!#CHAR:EmoBoy:Happy
Quelle misérable commencement vous faiTtes pitié !#CHAR:EmoBoy:Happy
2ème question à présent. Question relativement difficile#CHAR:EmoBoy:Happy
De combien de k-#CHAR:EmoBoy:Happy
AAAAAARGH attendez j'ai fait tomber ma carte#CHAR:EmoBoy:Annoyed
Purée qu'est-ce qu'il est a-agaçant à.. ramasser !!!#CHAR:EmoBoy:Annoyed
Je disais...#CHAR:EmoBoy:Happy
Quelle est la valeur numérique de la constante de la structure fine qui permet de quantifier la force de l'intéraction électromagnétique ?#CHAR:EmoBoy:Happy

    *[0,007 297 352 564 3]
    Vous êtes ma foi très cultivé ! #CHAR:EmoBoy:Happy
    On pourrait croire que vous avez tricher !#CHAR:EmoBoy:Happy
    *[0,008 453 795 274 1]
    ~comfort -= 1
    ~ChangeValue(-1)
    Oh quand même je croyais en vous la réponse est évidente ! C'est 0,007 297 352 564 3 tout le monde sait ça !#CHAR:EmoBoy:Happy
    *[0,008 854 923 264 8]
    ~comfort -= 1
    ~ChangeValue(-1)
    Oh quand même je croyais en vous la réponse est évidente ! C'est 0,007 297 352 564 3 tout le monde sait ça !#CHAR:EmoBoy:Happy
    *[0,007 297 654 781 6]
    ~comfort -= 1
    ~ChangeValue(-1)
    Oh quand même je croyais en vous la réponse est évidente ! C'est 0,007 297 352 564 3 tout le monde sait ça !#CHAR:EmoBoy:Happy

- Troisième question #CHAR:EmoBoy:Happy
Si imaginons je suis un présentateur télé qui parle à un agent d'accueil touristique et que on est dans un jeu vidéo dans lequel tu dois bien répondre à mes questions avec différentes réponses proposés,#CHAR:EmoBoy:Happy
Comment appelerais-tu ce jeu vidéo ?#CHAR:EmoBoy:Happy

    *[Hello You !]
    ~comfort -= 1
    ~ChangeValue(-1)
    Mmmmh moi je rapprocherais l'exclamation et je rajouterais une virgule, c'est nul !#CHAR:EmoBoy:Happy
    *[Hello, You!]
    Quelle réponse absolument parfaite, tu as le sens du détail !#CHAR:EmoBoy:Happy
    *[Hello, You]
    ~comfort -= 1
    ~ChangeValue(-1)
    Mmmmh je rajouterais justement un point d'exclamation pour donner un côté attractif.#CHAR:EmoBoy:Happy
    *[Hello, You !]
    ~comfort -= 1
    ~ChangeValue(-1)
    Mmmmmh je rapprocherais bien le point d'exclamation à ta place.#CHAR:EmoBoy:Happy

- Quatrième question !#CHAR:EmoBoy:Happy
Euuuuuuuh....#CHAR:EmoBoy:Happy
Il semblerait que j'ai égaré un dessin qui servait à la question...#CHAR:EmoBoy:Happy
Peu importe imagine un dessin d'une ferme,#CHAR:EmoBoy:Happy
Quels animaux seraient présents au milieu du dessin ?#CHAR:EmoBoy:Happy

    *[Des cochons]
    ~comfort -= 1
    ~ChangeValue(-1)
    Terrible ! Personnellement j'aurais dit des vaches !#CHAR:EmoBoy:Happy
    *[Des poules]
    ~comfort -= 1
    ~ChangeValue(-1)
    Terrible ! Personnellement j'aurais dit des vaches !#CHAR:EmoBoy:Happy
    *[Des moutons]
    ~comfort -= 1
    ~ChangeValue(-1)
    Terrible ! Personnellement j'aurais dit des vaches !#CHAR:EmoBoy:Happy
    *[Des vaches]
    Incroyable ! On a la même mentalité on est d'accord qu'ils y auraient des vaches, merci de le dire !#CHAR:EmoBoy:Happy
    
- Dernière et ultime question....#CHAR:EmoBoy:Happy
Tout repose sur cette question...#CHAR:EmoBoy:Happy
Est-ce que ça va ? Êtes-vous là ?#CHAR:EmoBoy:Happy
Quoi ?#CHAR:VOUS:Happy
Vous êtes...#CHAR:EmoBoy:Happy
Je-..#CHAR:VOUS:Happy
Oups ! on dirait qu'on s'égare un peu du sujet !#CHAR:EmoBoy:Happy
Personne n'a besoin de changer quand on s'amuse !#CHAR:EmoBoy:Happy
Je ne comprends pas... J'étais sûr que...#CHAR:VOUS:Happy
Allons donc ! On a presque fini !#CHAR:EmoBoy:Happy
D'accord...#CHAR:VOUS:Happy
\(Qu'est-ce qu'il s'est passé ?)#CHAR:VOUS:Happy
Dernière et ultime question !#CHAR:EmoBoy:Happy
Quelle est la recette secrète pour une bonne journée ?#CHAR:EmoBoy:Happy

    *[Rester jouer à des jeux vidéos toute la journée]
    *[Se reconnecter à la réalité]

- Non, non, non, NON ! Ce n'est pas bien.#CHAR:???:Happy
Tu ne dois pas changer qui tu es !#CHAR:???:Happy
C'est bien ce que tu veux ?#CHAR:???:Happy
Tu veux seulement te divertir ? N'est-ce pas ?#CHAR:???:Happy
...#CHAR:VOUS:Happy
Merci à vous d'être passé, je vous prie d'utiliser la porte de droite pour continuer.#CHAR:VOUS:Happy
Je crois que j'ai besoin de me reposer.#CHAR:VOUS:Happy
{ comfort > 0:
    ~HappyPlus()
}

->END
