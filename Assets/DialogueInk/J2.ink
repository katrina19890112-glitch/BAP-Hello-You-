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
-> END