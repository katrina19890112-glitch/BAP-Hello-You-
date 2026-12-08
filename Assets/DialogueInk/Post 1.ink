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

EXTERNAL Post()
EXTERNAL PostFinish()

~Post()

~SetComfortThisPNJ(comfort)
C'était vraiment une journée épuisante ! #CHAR:VOUS:Happy
J'ai quand même vu un robinet qui parle et un bébé me parler de la biométrie ! #CHAR:VOUS:Happy
Quoi comment ça la Jauge me suit encore ici ? #CHAR:VOUS:Happy
Drôle de métier, fin bon tant que je suis payé ! #CHAR:VOUS:Happy
Je vais pas m'en plaindre ! #CHAR:VOUS:Happy
~PostFinish()
