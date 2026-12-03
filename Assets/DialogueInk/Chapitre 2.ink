VAR comfort = 2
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

~TimerCV(10)
~SetJaugeMode(0)
Je suis un violon pdtrrrr. #CV: 
Comme si un Violon allez arriver mainte...#CHAR:VOUS:Happy
~SetComfortThisPNJ(comfort)
~AnimPerso(1)
Excusez moi, j'ai perdu ma partition, est-ce que vous l'auriez vu ? #CHAR:Violon:Sad
(mdrrr même intéraction qu'hier !) #CHAR:VOUS:Happy
Attend c'est vraiment un violon ! #CHAR:VOUS:Happy
~DivideJauge()
Pardon ? #CHAR:Violon:Sad
Euh non rien, tenez il est là ! #CHAR:VOUS:Happy
~MergeJauge()
Merci...#CHAR:Violon:Sad
Dites ça vous dit un jeu ?#CHAR:Violon:Sad
    ~ ScatterChoices()
    *Ignoré.
    Oui, désolé, vous disiez.#CHAR:VOUS:Happy
    Non t'en fais pas mon grand c'est rien.#CHAR:Violon:Happy
    *Je crois que c'est juste un réve.
    ~comfort -= 1
    ~ChangeValue(-1)
    *Simon.
    ~Simon()
    Waaah c'était quoi ça ?#CHAR:VOUS:Happy
    T'as juste chanter mec...#CHAR:Violon:Sad
    ~HappyPlus()
- Merci Beaucoup en tout cas, sur ce au revoir !#CHAR:Violon:Happy
Au revoir...#CHAR:VOUS:Happy
~AnimPerso(2)

