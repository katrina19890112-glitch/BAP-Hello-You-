VAR comfort = 3
VAR simonSuccess = false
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
ticket de concert#CV:

~SetComfortThisPNJ(comfort)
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
\(Je comprends à peu près, ça va.)#CHAR:VOUS:Happy
🎶🎶🎵🎵🎶🎵🎶!#CHAR:Nonimitation:Happy
\(J'aurais mieux fait de me taire...)#CHAR:VOUS:Happy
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

-> END