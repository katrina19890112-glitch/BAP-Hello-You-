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
Pardon ? #CHAR:Violon:Sad
Euh non rien, tenez il est là ! #CHAR:VOUS:Happy
Merci...#CHAR:Violon:Sad
Dites ça vous dit un jeu ?#CHAR:Violon:Sad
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
    
- Et dis moi au fait qu'est ce que tu fais de beau à rester planter là !#CHAR:Violon:Happy
Bah moi je bosse ici, c'est mon métier de vous rendre heureux, tiens par exemple:
    *Pis... dans le violon.
    Allez tiens prend ça !!!.#CHAR:VOUS:Happy
    QUOI MAIS QU'EST CE QUE VOUS FAITES ???!?#CHAR:Violon:Happy
    ~comfort -= 2
    ~ChangeValue(-2)
    *Citer votre performance d'hier.
    ~comfort += 1
    ~ChangeValue(1)
    *Raconter une blague.
    Comment appelle-t-on une vache qui joue d'un instrument ? #CHAR:VOUS:Happy
    Je sais pas. #CHAR:Violon:Happy
    Un meuh-sicien !#CHAR:VOUS:Happy
    Oh pas mal je ne la connaissais pas !#CHAR:Violon:Happy
    ~comfort += 1
    ~ChangeValue(1)
    
- Merci Beaucoup en tout cas, sur ce au revoir !#CHAR:Violon:Happy
Au revoir...#CHAR:VOUS:Happy
~AnimPerso(2)

