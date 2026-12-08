VAR comfort = 3
VAR simonSuccess = false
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
        Euh... en fait je crois que je vais y aller. CHAR:Nonimitation:Sad #FX:Explosion
        (Mince, j'ai fait fuir la NOMINATION...) #CHAR:VOUS:Sad
        ~client_actuel = 2
        -> 2emclient
    - 2:
        ~AnimPerso(2)
        Vous êtes beaucoup trop bizarre, au revoir ! #CHAR:Souris:Sad #FX:Explosion
        (Bon, celui-là non plus n'est pas convaincu...) #CHAR:VOUS:Sad
        ~client_actuel = 3
        -> 3emclient
    - 3:
        ~AnimPerso(2)
        Je préfère aller voir ailleurs. #CHAR:Krypton:Normal #FX:Explosion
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
🎵🎶🎵🎵🎶 #CHAR:Guitare:Happy

    *[Hein ? Bonjour ?]
    🎶h, pardon. Bonjour! #CHAR:Guitare:Happy
    *[Sal🎵ttt]
    ~comfort -= 1
    ~ChangeValue(-1)
    🎵?! Tu te moques de moi? Bon.. tant pis. #CHAR:Guitare:Sad

- Je m'appelle "Nonimitation"#CHAR:Nonimitation:Happy
\(Non... imitation ??.. Hein..?)#CHAR:VOUS:Happy
Tu sais où est le prochain concert du groupe "🎶🎵"?#CHAR:Nonimitation:Happy

    *[Qui ça?]
    T’es un larper en fait, 🎶hah🎵h🎶ah!! Je t’ai vu avec l’invitation y a 2 secondes! #CHAR:Nonimitation:Happy
    *[à 🎵🎶🎶🎵. Je crois🎶!  ]  #CHAR:Nonimitation:Happy
    ~comfort -= 1
    ~ChangeValue(-1)
    T’es ridicule ! a🎵h🎶ah! Cette mélodie n’est pas la tienne! #CHAR:Nonimitation:Sad
    *[à Modia !]
    ~comfort += 1
    ~ChangeValue(1)
    🎵🎵h.. tu faisais pas semblant de lire alors! Tant mieux, je déteste les larpers! #CHAR:Nonimitation:Happy
    
- Enfin, je le s🎶vais déjà, parce que c’est moi leur pr🎵chaine recrue!#CHAR:Nonimitation:Happy
Ah, oui...#CHAR:VOUS:Happy
Tu l’as bien remarqué, non ? He🎶n ? dis-le! #CHAR:Nonimitation:Happy
🎵🎶🎵 est un peu ma langue natale! Ça saute aux yeux!#CHAR:Nonimitation:Happy
\(Je comprends à peu près, ça va.\)#CHAR:VOUS:Happy
🎶🎶🎵🎵🎶🎵🎶!#CHAR:Nonimitation:Happy
\(J'aurais mieux fait de me taire...\)#CHAR:VOUS:Happy
 ‘fin t’as compris 🎶ah🎶a, la prochaine invitation elle viendra de m🎵i! #CHAR:Nonimitation:Happy
 
    *[C'est pas trop mon style mais...]
    ~comfort -= 2
    ~ChangeValue(-2)
    He🎶n ?! Si ! Tout le m🎵nde aime ce st🎶le ! #CHAR:Nonimitation:Sad
    *[T'as grave la classe ! J'ai hâte d'écouter tes musiques !]
    ~comfort += 2
    ~ChangeValue(2)
    C'est tr🎵p gentil ! T'auras des places gratu🎶tes !#CHAR:Nonimitation:Happy
    *[Ouais...]
    Yep y🎵p yep!#CHAR:Nonimitation:Happy
    
- Fin br🎶f, je suis une vraie fan !#CHAR:Nonimitation:Happy
J'adore leur chanson "🎵🎵🎶" !#CHAR:Nonimitation:Happy
L'écriture est w🎵🎵w ! Et le rythm🎶....#CHAR:Nonimitation:Happy
T'es passionnée, ça se voit !#CHAR:VOUS:Happy
Yep.#CHAR:Nonimitation:Happy
Allez, tiens ! Joue un peu !#CHAR:Nonimitation:Happy
C'est un... Simon ?#CHAR:VOUS:Happy
Yep! Allez, impressionne-moi !#CHAR:Nonimitation:Happy

~Simon()
Yep! Allez, impressionne-moi ! #CHAR:Guitare:Happy
{ simonSuccess:
    ->gagne
- else:
    ->perdu
}
===gagne===
Wo🎵🎵w, t'as le rythme d🎵ns la peau, je reconnais ! #CHAR:Nonimitation:Happy
->generale
===perdu===
Hm... T'as fait de ton mieux, on va dire ça c🎵mme ça... #CHAR:Nonimitation:Sad
->generale
===generale===

fin maintenant tu comprends, la mus🎶que c'est aussi de la mém🎵risation !#CHAR:Nonimitation:Happy
Ils sont un peu comm🎶 le piano d'un orch🎶stre, tu vois ?#CHAR:Nonimitation:Happy
Y a pas 2 gr🎵upes comme eux !#CHAR:Nonimitation:Happy
Tu peux me dire où je dois partir pour me rendre à M🎵dia?#CHAR:Nonimitation:Happy

    *[J'espère que tu deviendras connu bientôt ! Vers Modia, c'est porte 4.]
    ~comfort -= 2
    ~ChangeValue(-2)
    He🎶n ? Mais je le suis déjà ! Br🎵f... à plus.#CHAR:Nonimitation:Sad
    *[Porte 4, tout droit direction Modiaaaa!!]
    ~comfort += 1
    ~ChangeValue(1)
    T’as tout compris, à plus mon p🎵t🎶🎶!#CHAR:Nonimitation:Happy
    *[Hall 3, puis Hall 1, puis Porte 3, puis Hall 5, puis porte 8, puis...]
    J’écrirais une chanson sur ta folie, en attendant, CIA🎵🎵!#CHAR:Nonimitation:Happy

- Yep yep, comme tu dis. Ciao!#CHAR:VOUS:Happy
{ comfort > 0:
    ~HappyPlus()
}
~AnimPerso(2)
~client_actuel = 2
-> 2emclient


===2emclient===
~comfort = 2
~SetJaugeMode(0)

~CVImage(2)
#CV: 

~SetComfortThisPNJ(comfort)
~CVImageStop()
~AnimPerso(1)


Ticket d'invitation festival du fromage \(évènement particulier : la présentation de la dernière étape du fromage : l'affinage\)#CV:
~AnimPerso(1)
Bonjour....#CHAR:Souris:Happy
Yo ! #CHAR:VOUS:Happy
J'ai perdu mon ami le chat, vous pouvez m'aider ? #CHAR:Souris:Happy

    *[Je ne sais pas où le chat est parti, désolé...]
    Ah ! D'accord... c'est pas grave#CHAR:Souris:Happy
    *[Euh..... Par là ! Je crois.]
    ~comfort -= 1
    ~ChangeValue(-1)
    Mais je viens de là-bas... Tant pis, je le retrouverais un autre jour.#CHAR:Souris:Sad

- Parlons de fromage à la place! #CHAR:Souris:Happy
Euh... pourquoi pas?...#CHAR:VOUS:Happy
Vous aimez ça ?#CHAR:Souris:Happy

    *[Oui ça va, j'en mange de temps en temps.]
    ~comfort += 1
    ~ChangeValue(1)
    Trop bien !! J'en mange tous les jours moi !#CHAR:Souris:Happy
    *[Ça dépend les occasions !]
    ~comfort -= 1
    ~ChangeValue(-1)
    Ça se mange peu importe l'occasion ! Dis pas n'importe quoi.#CHAR:Souris:Sad
    *[Ma famille en mange, mais c'est tout.]
    Je demandais surtout ton avis à toi... Mais ok !#CHAR:Souris:Normal
    *[Je suis pas très fan, désolé !]
    ~comfort -= 1
    ~ChangeValue(-1)
    Hein ?? Mais ça va pas ? Je vais te faire changer d'avis !#CHAR:Souris:Sad

- Tu sais comment on fait du fromage ?#CHAR:Souris:Normal
Honnêtement, je sa-#CHAR:VOUS:Happy
Moi oui !#CHAR:Souris:Normal
\(Oh non... pas encore quelqu'un qui parle beaucoup...)#CHAR:VOUS:Happy
C'est super simple, d'abord tu prépares le lait.#CHAR:Souris:Normal
Ensuite il y a le caillage, c'est pour isoler la matière solide de l'eau !#CHAR:Souris:Normal
Tu savais que pour 10 litres de lait on obtient seulement 1kg de fromage ?#CHAR:Souris:Normal

    *[Non, je savais pas...]
    Hmm... ça m'étonne pas trop... Mais c'est pas grave !#CHAR:Souris:Normal
    *[C'est... intéressant ? ]
    ~comfort += 1
    ~ChangeValue(1)
    Je sais je sais, et c'est pas fini !#CHAR:Souris:Happy
    *[Oui, je savais..]
    Mouais... pas besoin de faire semblant...#CHAR:Souris:Normal
    *[T'es un expert un peu, ça se voit.]
    Ouais ! T'as l'oeil.#CHAR:Souris:Normal

- Ensuite il y a l'égouttage, c'est pour enlever l'humidité ! #CHAR:Souris:Happy
S'il est trop humide, il se conserve moins longtemps, c'est nul !#CHAR:Souris:Happy
\(Comme une impression de déjà-vu...\)#CHAR:VOUS:Happy
J'aime bien avoir un grand stock de fromage...#CHAR:Souris:Normal
Puis y a le moulage.#CHAR:Souris:Normal
Tout est dans le nom, c'est pour lui donner la forme qu'on veut !#CHAR:Souris:Normal
Puis il y a le-...#CHAR:VOUS:Happy
Puis y a le salage, c'est pour faire ressortir le goût !#CHAR:Souris:Normal
Fiouu... Attendez je reprends un peu mon souffle...#CHAR:Souris:Normal
\(Souffle moins fort... j'arrive à peine à garder mes yeux ouverts là...\)#CHAR:VOUS:Happy

    ~ChoiceMotion("1,2,3", 0.6, 0.25)
    *[Et enfin, l'affinage !]
    ~comfort += 1
    ~ChangeValue(1)
    Oooh tu t'y connais en fait ! Pas mal#CHAR:Souris:Happy
    *[C'est quoi la dernière étape ?]
    C'est l'affinage ! C'est à ce moment que ça devient VRAIMENT du fromage !#CHAR:Souris:Normal
    *[T'en as du souffle, le chat doit s'amuser en jouant avec toi !]
    ~comfort -= 1
    ~ChangeValue(-1)
    Euh... Oui j'imagine, mais c'est pas le sujet !#CHAR:Souris:Sad

- Enfin bref, j'adore le fromage ! Je sais pas si t'avais remarqué...#CHAR:Souris:Normal
Tu pourras prévenir le chat que je le cherche ?#CHAR:Souris:Normal
J'ai du fromage sur le feu, je dois m'absenter !#CHAR:Souris:Happy

    ~ChoiceMotion(0, 0.6, 0.25)
    *[Que si tu m'offres du fromage de qualité !]
    Mouais ça peut se faire, je te ramènerai ça ! À plus !#CHAR:Souris:Sad
    *[Si j'oublie pas, oui.]
    ~comfort -= 1
    ~ChangeValue(-1)
    Euh... Ouais ! Au revoir !#CHAR:Souris:Normal

- Ouais, au revoir ! #CHAR:VOUS:Happy

{ comfort > 0:
    ~HappyPlus()
}
~AnimPerso(2)
~client_actuel = 3
-> 3emclient


===3emclient===
~comfort = 2
~SetJaugeMode(0)

~CVImage(3)
#CV: 

~SetComfortThisPNJ(comfort)
~CVImageStop()
~AnimPerso(1)

\*snif\*#CHAR:Krypton:Normal

    *[Vous allez bien ??]
    Nooon.. \*snif\* On fait que se moquer de moi!!#CHAR:Krypton:Normal
    *[Doucement! Prenez un mouchoir !]
    ~comfort -= 1
    ~ChangeValue(-1)
    J'en ai pas... \*snif\* Et vous non plus... \*snif\*#CHAR:Krypton:Normal

- Potassium m'a tout pris!!#CHAR:Krypton:Normal
Qui ?#CHAR:VOUS:Happy
Potassium ! \*snif\* Il est connu \*snif\* quand même...#CHAR:Krypton:Normal
C'est injus- \*snif\* -te!! Y a même pas un seul K dans son prénom!!#CHAR:Krypton:Normal

    *[Comment ça ? Explique-moi ! Je comprends pas...]
    \*snif\* t'es pas le gaz le plus noble du tableau toi...#CHAR:Krypton:Normal
    *[C'est pas grave de pleurer, ça fait du bien !]
    Je veux pas pleurer \*snif\*#CHAR:Krypton:Normal
    *[Je comprends pas tout... mais je pense que t'as raison.]
    ~comfort += 1
    ~ChangeValue(1)
    Tu le *snif* penses vraiment?... \*snif\* #CHAR:Krypton:Normal

- J'aimerais telle- *snif* -ment qu'on m'écoute \*snif\* #CHAR:Krypton:Normal
\*snif\* \*snif\* Khhhhh \*snif\*#CHAR:Krypton:Normal
Je le détesteeeeeeeeeeee- \*snif\* -eeeeeee \*snif\* #CHAR:Krypton:Normal
Je sais \*snif\* pas quoi \*snif\* faire...#CHAR:Krypton:Normal
\(Il est inconsolable...\)#CHAR:VOUS:Happy
\(Qu'est qui pourrait lui remonter le moral...?\)#CHAR:VOUS:Happy
\(Réfléchis réfléchis... ça peut pas être si dur...\)#CHAR:VOUS:Happy

    ~ScatterChoices()
    *[C'est peut-être pas si grave, je suis sûr que tu peux t'en remettre !]
    ~comfort -= 1
    ~ChangeValue(1)
    Mais c'est impor- \*snif\* -tant pour \*snif\* moi...#CHAR:Krypton:Normal
    *[Tu devrais en parler à tes supérieurs, j'y peux rien...]
    ~comfort -= 2
    \*snif\* \*snif\* Ok... \*snif\*#CHAR:Krypton:Normal
    *[Ça ira mieux bientôt t'inquiètes pas...]
    Mais \*snif\* c'est comme \*snif\* ça depuis long- \*snif\* -temps...#CHAR:Krypton:Normal
    
- Personne me \*snif\* soutient...#CHAR:Krypton:Normal
Même vous \*snif\*... \*snif\* alors que \*snif\* c'est votre boulot !!#CHAR:Krypton:Normal
\(Pas vraiment en fait...\)#CHAR:VOUS:Happy
\*snif\* je me trompe \*snif\* hein ?#CHAR:Krypton:Normal
Vous me soutenez \*snif\* vous ?#CHAR:Krypton:Normal
Je...#CHAR:VOUS:Happy

    *[Hmm.. Dans un certain sens... oui.]
    C'est vrai? \*snif\* Mer- \*snif\* -ci beaucoup...#CHAR:Krypton:Normal
    *[Je fais de mon mieux...]
    \*snif\* C'est pas... \*snif\* assez...#CHAR:Krypton:Normal
    *[Tu devrais essayer de te relaxer...]
    Mais \*snif\* je fais de \*snif\* mon mieux ! \*snif\*#CHAR:Krypton:Normal
    
- \*snif\* Vous savez pas \*snif\* quoi me \*snif\* dire...#CHAR:Krypton:Normal
C'est \*snif\* pas grave \*snif\*...#CHAR:Krypton:Normal
Peut-être \*snif\* vous connaissez \*snif\* quelqu'un qui \*snif\* peut m'aider ?#CHAR:Krypton:Normal
Bonne chance ! Et au revoir.#CHAR:VOUS:Happy

{ comfort > 0:
    ~HappyPlus()
}


-> END