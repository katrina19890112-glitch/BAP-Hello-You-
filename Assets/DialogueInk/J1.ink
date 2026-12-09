VAR comfort = 3
VAR client_actuel = 1
EXTERNAL CVImage(amount)
EXTERNAL CVImageStop()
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

~client_actuel = 1
-> 1emclient

=== LOSE ===
{ client_actuel:
    - 1:
        ~AnimPerso(2)
        Euh... en fait je crois que je vais y aller. #CHAR:EmoBoy:Annoyed #FX:Explosion
        (Mince, j'ai fait fuir EmoBoy...) #CHAR:VOUS:Sad
        ~client_actuel = 2
        -> 2emclient
    - 2:
        ~AnimPerso(2)
        Vous êtes beaucoup trop bizarre, au revoir ! #CHAR:Cadum:Angry #FX:Explosion
        (Bon, celui-là non plus n'est pas convaincu...) #CHAR:VOUS:Sad
        ~client_actuel = 3
        -> 3emclient
    - 3:
        ~AnimPerso(2)
        Je préfère aller voir ailleurs. #CHAR:Robinet:Sad #FX:Explosion
        -> END
}

===1emclient===
~SetJaugeMode(0)
~TimerCV(30)

~CVImage(1)
#CV:

~SetComfortThisPNJ(comfort)
~CVImageStop()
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

- Et bien en tout cas bienvenue à l'île de Katamari !#CHAR:VOUS:Happy
Ici vous pouvez trouver...#CHAR:VOUS:Happy
...#CHAR:VOUS:Happy
(Il n'a pas l'air très emballé parce que ce que je dis...)#CHAR:VOUS:Happy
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
    LA MEILLEURE BLAGUE QUE J'AI ENTENDU DE MA VIE, NAN ELLE EST VRAIMENT RIGOLOTE CELLE-LÀ ! #CHAR:EmoBoy:Laugh
    *[Abandonner la blague]
    ~comfort -= 1
    ~ChangeValue(-1)
    Ok nan elle est pas si drôle que ça...#CHAR:VOUS:Happy
    Ah j'avais quand même envie de l'entendre, toutes les blagues sont bonnes...#CHAR:EmoBoy:Happy

- Okay attendez moi j'en ai une bonne.#CHAR:EmoBoy:Happy
Pourquoi les poissons n'aiment pas Internet ? #CHAR:EmoBoy:Happy
Parce qu'ils ont peur du net.#CHAR:EmoBoy:Happy

    *[Ah, pas mal.]
    Je suis nouveau dans le monde de l'humour je suis content que cela vous plaise.#CHAR:EmoBoy:Happy
    *[TROP DROLEEEEEEE!!!!!]
    ~comfort += 2
    ~ChangeValue(2)
    Je suis nouveau dans le monde de l'humour je suis content que cela vous plaise.#CHAR:EmoBoy:Happy
    *[Je la connaissais déjà.]
    ~comfort -= 1
    ~ChangeValue(-1)
    Ah...#CHAR:EmoBoy:Annoyed
    
- D'ailleurs en parlant d'Internet vous vous y intéressez ?#CHAR:VOUS:Happy
Parce que moi carrément ?#CHAR:VOUS:Happy
Par exemple.#CHAR:VOUS:Happy
Moi j'ai l'habitude de regarder pleins de vidéos de Notubers, c'est quand même trop sympa quand genre d'un coup sans que tu te rendes compte, d'un coup ton Notuber préféré fait une vidéo sur ton jeu préféré c'est genre CARRÉMENT TROP BIEN !! Parce que dès que je rentre, bonjour monsieur l'ordinateur devant le p'tit goûter c'est la meilleure chose du monde...vfhdipxhodvifshoghioufhiudhidfiuhuuhifdihuuhibhfihbuhvfdfd#CHAR:VOUS:Happy #OVERTALK:
    
    *[\(Continuer sur votre lancée)]
    ~comfort -= 1
    ~ChangeValue(-1)
    Et attends, est-ce que je t'ai parlé de mon jeu PRÉFÉRÉ ???#CHAR:VOUS:Sad
    C'est trop bien parce que en fait dans le jeu tu peux genre genre construire des trucs comme je sais pas... DES MAISONS !!!! C'est typiquement le genre de jeu bac à sable comme j'aime bien l'appeler et attends ILS ONT FAIT UNE MISE À JOUR DE FOU ! Ouais le jeu est continuellement remis à jour et y'a même des fois des DLC payants qui se rajoutent mais pas que...zaoihfehdhsfhejhiojhgidshiofjdshoiufhuhudiihufsdihuhiufsw#CHAR:VOUS:Sad
    ->q2
    
    *[\(Revenir à la réalité)]
    ->realite
    
        ===q2===
        *[Continuer alors que tu devrais arrêter]
        ~comfort -= 1
        ~ChangeValue(-1)
        MAIS ATTENDS C'EST PAS ÇA LE PIRE !!!#CHAR:VOUS:Annoyed
        Dans mon jeu devine ce qu'ils ont osé rajouter...#CHAR:VOUS:Annoyed
        DES LICORNES !!!!#CHAR:VOUS:Annoyed
        En fait quand j'étais petit, j'étais très fan de licorne, notamment avec ce fameux dessin animé de licornes là c'est quoi déjà... Tu sais genre c'est pas un cheval ni une licorne c'est l'autre là... Et du coup là où je voulais en venir c'est...#CHAR:VOUS:Annoyed
        Fin bref où j'en étais-je..#CHAR:VOUS:Annoyed
        ->q3
        
        *[Vraiment arrête de parler mec là c'est chaud]
        ~comfort += 1
        ~ChangeValue(1)
        ->realite

            ===q3===
            *[Continuer]
            ~comfort -= 1
            ~ChangeValue(-1)
            En fait, tu sais j'adore les jeux vidéos. #CHAR:VOUS:Annoyed
            Ça me permet d'ignorer tous mes problèmes et genre c'est comme si je me sentais vivant d'une autre manière.#CHAR:VOUS:Sad
            Ça déprimait un peu ma maman avant.#CHAR:VOUS:Sad
            Je... suis désolé pour vous.#CHAR:EmoBoy:Sad
            T'inquiète mais rien qu'hier j'ai encore acheté trois jeux alors que je sais que j'ai encore des trucs à régler.#CHAR:VOUS:Sad
            Enfin c'est pas pour rien que je fais ce métier mais en vérité je veux juste... tu sais...#CHAR:VOUS:Sad
            ->q4
            
            *[ARRÊTEZ DE PARLER]
            ~comfort += 1
            ~ChangeValue(1)
            ->realite
                    
                ===q4===
                *[Continuer]
                ~comfort -= 1
                ~ChangeValue(-1)
                En fait, tu sais j'adore les jeux vidéos. Ça me permet d'ignorer tous mes problèmes et genre c'est comme si je me sentais vivant d'une autre manière.#CHAR:VOUS:Happy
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
                    ->END
                    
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
    Euh...#CHAR:EmoBoy:Annoyed
    J'ai dis que je ne voulais pas en parler...#CHAR:EmoBoy:Annoyed
    *[Ne pas trop en dire]
    ~comfort += 1
    ~ChangeValue(1)
    ...#CHAR:VOUS:Happy
    Mais bref, je sais que tôt ou tard il faudrait que j'en parle à des proches...#CHAR:EmoBoy:Happy
    N'hésitez pas à porter ce qu'il vous plaît, peu importe ce que les autres peuvent penser.#CHAR:VOUS:Happy
    Oui c'est vrai, merci.#CHAR:VOUS:Happy

- Assez tergiversé, ici vous pouvez retrouver de tout !#CHAR:VOUS:Happy
Coiffeur, magasin de vêtements et tout ce genre de choses !#CHAR:VOUS:Happy
Il faudra que vous vous dirigeriez droit vers ScraperVille !#CHAR:VOUS:Happy
Merci.#CHAR:EmoBoy:Happy
{ comfort > 0:
    ~HappyPlus()
}

~AnimPerso(2)
#CHAR:EmoBoy:Happy
~client_actuel = 2
-> 2emclient


===2emclient===
~comfort = 3
~SetJaugeMode(0)

~CVImage(2)
#CV:

~SetComfortThisPNJ(comfort)
~CVImageStop()
~AnimPerso(1)
Salut monsieur de l'accueil ! Tu m'aides à réviser ? #CHAR:Cadum:Normal #ENDOVERTALK:
J'ai pas beaucoup de temps par contre... Je dois me dépêcher sinon je serais en retard ! #CHAR:Cadum:Normal
Salut ! #CHAR:Vous:Normal

    *[Ok ! mais je suis pas sûr de connaître les questions.]
    ~comfort -= 1
    ~ChangeValue(-1)
    Votre supérieur m'a dit que vous aviez le manuel... #CHAR:Cadum:Normal
    *[Bien sûr!]
    ~comfort += 1
    ~ChangeValue(1)
    Super! Merci beaucoup monsieur #CHAR:Cadum:Happy

- Posez moi n'importe quelle question qui pourrait être dans l'éval. #CHAR:Cadum:Normal
Je serai y répondre ! Normalement... #CHAR:Cadum:Normal
(Il y avait quoi sur ce manuel déjà?...) #CHAR:Vous:Normal

    *[Quels sont les deux pays qui ont la plus longue frontière internationale commune ?]
    ~comfort += 1
    ~ChangeValue(1)
    C'est simple ! le Canada et les États-Unis ! #CHAR:Cadum:Happy
    *[Vers quelle destination mène la porte 4 ?]
    ~comfort -= 2
    ~ChangeValue(-2)
    Je suis pas sûr que ce soit dans l'éval ça.... #CHAR:Cadum:Annoyed
    *[C'est quoi la pénicilline ?]
    Un antibiotique, mais c'est pas dans l'éval ! #CHAR:Cadum:Normal

- Une deuxième s'il vous plaît monsieur de l'accueil! #CHAR:Cadum:Normal
    
    *[C'est quoi le sens de la vie ?]
    ~comfort -= 1
    ~ChangeValue(-1)
    C'est une interrogation personnelle ?... Je sais pas... #CHAR:Cadum:Normal
    *[Pourquoi la Tour Eiffel grandit en été ?]
    ~comfort += 1
    ~ChangeValue(1)
    Grâce à la dilatation thermique ! #CHAR:Cadum:Happy

- Vous saviez que la Tour Eiffel gagne jusqu'à 15 centimètres en été ?? #CHAR:Cadum:Happy
C'est fascinant moi je trouve, vous trouvez pas monsieur de l'accueil ? #CHAR:Cadum:Happy
C'est.... très spécial ! On va dire ça comme ça. #CHAR:Vous:Normal
Allez encore une autre s'il vous plaît ! #CHAR:Cadum:Normal
(Quelque chose de dur... comme ça il me laissera tranquille...) #CHAR:Vous:Normal

    *[Est-ce que la langue est utile en biométrie ?]
    ~comfort += 1
    ~ChangeValue(1)
    Oui ! l'empreinte linguale est unique à chacun, comme l'empreinte digitale ! #CHAR:Cadum:Happy
    *[Combien de temps la lumière du Soleil met-elle environ pour atteindre la Terre ?]
    8 minutes et... 20 secondes ? je crois. Mais c'est pas dans le contrôle !! #CHAR:Cadum:Normal
    *[Comment devenir viral sur internet ?]
    ~comfort -= 1
    ~ChangeValue(-1)
    Je sais pas et je m'en fiche ! Moi je veux juste réussir mon éval... #CHAR:Cadum:Annoyed
    
- Encore encore !! #CHAR:Cadum:Happy
Combien encore ? #CHAR:Vous:Normal
Au moins une dernière monsieur de l'accueil ! #CHAR:Cadum:Normal

    *[Donne-moi la superficie de l'aéroport au centimètre près.]
    ~comfort -= 1
    ~ChangeValue(-1)
    ... Tu m'aides pas là... #CHAR:Cadum:Annoyed
    *[Comment on appelle la sensation de froid au cerveau lorsque l'on mange une glace ?]
    ~comfort += 1
    ~ChangeValue(1)
    Ganglioneuralgie sphénopalatine ! Aussi dit gel du cerveau ! #CHAR:Cadum:Happy
    *[Avec quel pays la France partage-t-elle sa plus longue frontière ?]
    C'est surprenant, mais c'est le Brésil ! Parcontre... t'es sûr c'est dans le contrôle ça?... #CHAR:Cadum:Normal

- Je crois que je suis prêt pour l'éval !! #CHAR:Cadum:Normal
Merci beaucoup monsieur de l'accueil ! #CHAR:Cadum:Normal
Pas de problème, bonne chance pour ton contrôle. #CHAR:Vous:Normal
Bonne journée !! #CHAR:Cadum:Normal
{ comfort > 0:
    ~HappyPlus()
}
~AnimPerso(2)
#CHAR:Cadum:Normal
~client_actuel = 3
-> 3emclient

===3emclient===
~comfort = 1
~SetJaugeMode(0)

~CVImage(3)
#CV:

~SetComfortThisPNJ(comfort)
~CVImageStop()
~AnimPerso(1)
#CHAR:Robinet:Sad
Bonjour cher-#CHAR:VOUS:Happy
Bonjour... #CHAR:Robinet:Sad
Bien le bonjour et bienvenu ! #CHAR:VOUS:Sad
(JE RÊVE OÙ SON CONFORT EST AU PLUS BAS LÀ ?) #CHAR:VOUS:Sad
(Faut que je réponde bien comme il faut, pas le droit à l'erreur.) #CHAR:VOUS:Sad
(C'est genre, le boss final de la journée.) #CHAR:VOUS:Sad
Je cherche... mon propriétaire... l'avez-vous.... vu ? #CHAR:Robinet:Sad
(QU'EST-CE QUE JE RÉPONDS ?) #CHAR:VOUS:Sad

    *[Non ?]
    Arff... #CHAR:Robinet:Sad
    *[Peut-être dans l'océan ?]
    Mmmmh... #CHAR:Robinet:Sad
    T'es un plaisantin, toi... #CHAR:Robinet:Sad
    
- \(Ouf... Il n'est pas parti.) #CHAR:VOUS:Sad
Monsieur ?... #CHAR:Robinet:Sad
Oups ! Désolé ! #CHAR:VOUS:Sad
Dites, vous pouvez... au moins me... tenir compagnie ?  #CHAR:Robinet:Sad
(Pourquoi il parle si lentement...) #CHAR:Vous:Sad
Client – Juste.... un peu.... #CHAR:Robinet:Sad

    *[Oui, mais pas longtemps ! Il y a d'autres clients.]
    ~comfort -= 1
    ~ChangeValue(-1)
    Oh... D'accord... #CHAR:Robinet:Sad
    *[Je peux que vous écouter, donc oui.]
    ~comfort += 1
    ~ChangeValue(1)
    C'est vrai ? Merci...#CHAR:Robinet:Sad

- Il y a.... pas longtemps.... je servais encore... de l'eau... #CHAR:Robinet:Sad
(Avec un débit d'un verre à la minute ?) #CHAR:Vous:Sad
Mais..... il m'a remplacé..... je crois... #CHAR:Robinet:Sad
Je suis.... tellement triste...... #CHAR:Robinet:Sad
Il m'avait... promis.... de très... grandes.... choses... #CHAR:Robinet:Sad
(Il n'a pas de larmes, il fait semblant non ?) #CHAR:Vous:Sad

    *[Ça finira par passer.]
    T'es... sûr ...?#CHAR:Robinet:Sad
    *[T'as pas de larmes, t'es sûr que t'es vraiment triste ?]
	~comfort -= 1
    ~ChangeValue(-1)
    Parce que... je ne.... peux pas... je suis..... bouché.....#CHAR:Robinet:Sad

-  Je... devrais peut-être.... me ressaisir... #CHAR:Robinet:Sad
Vous.... pensez...? #CHAR:Robinet:Sad
Euh... #CHAR:Vous:Sad

    *[Peut-être ?]
    Oui. Je pense ? Enfin... je suis pas psy. #CHAR:VOUS:Sad
    Ok.... je me.. concentre.... alors !...#CHAR:Robinet:Sad
    *[L'avenir nous le dira.]
    ~comfort -= 1
    ~ChangeValue(-1)
    Enfin, je sais pas.... #CHAR:VOUS:Sad
    Tu ne.... m'aides.... pas trop.....#CHAR:Robinet:Sad
    *[Ton ancien propriétaire s'en mordra les doigts plus tard !]
    Je.... veux pas.... y... penser.... #CHAR:Robinet:Sad
    *[Tu devrais penser à autre chose.]
    ~comfort += 1
    ~ChangeValue(1)
    Mais... je pense... tout le temps... au... lavabo...#CHAR:Robinet:Sad
    
-  Attends, je crois que j'ai eu une révélation...#CHAR:Robinet:Normal
J'ai compris..... #CHAR:Robinet:Normal
J'AI COMPRIS !!! #CHAR:Robinet:Normal
(Wow... Pourquoi il est devenu doré d'un coup ?) #CHAR:Robinet:Gold
JE VIENS DE !! DÉBLOQUER !! LE SKIN DORÉ !! #CHAR:Robinet:Gold
JE REPRENDS !! MON EAU EN MAIN !! #CHAR:Robinet:Gold
JE NE SERAI !! PLUS JAMAIS !! TRISTE !! #CHAR:Robinet:Gold
EN PLUS C'EST SA !! FAUTE !! #CHAR:Robinet:Gold
JE REPRENDS !! MON EAU EN MAIN !! #CHAR:Robinet:Gold
MERCI !! C'EST GRACE À VOUS !! #CHAR:Robinet:Gold

    *[Des clients attendent.]
    ~comfort -= 2
    ~ChangeValue(-2)
    Je veux pas vous virer, mais ils attendent... #CHAR:VOUS:Gold
    VA TE FAIRE LAVER !!! C'est vraiment pas cool. #CHAR:Robinet:Gold
    *[De rien !]
    Ah euh.... de rien ! Content que t'ailles mieux ! #CHAR:VOUS:Gold
    MERCI ! MERCI ! À PLUS !!! #CHAR:Robinet:Gold
    *[ J'ai fait que mon travail...]
    Mais de rien ! #CHAR:VOUS:Gold
    SI !! VOUS M'AVEZ SUPPORTÉ !! #CHAR:Robinet:Gold

- Au revoir ! #CHAR:Robinet:Gold
(Il était vraiment spécial lui...) #CHAR:VOUS:Gold
{ comfort > 0:
    ~HappyPlus()
}

->END
