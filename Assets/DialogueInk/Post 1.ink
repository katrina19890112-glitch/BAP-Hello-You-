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
~AnimPerso(1)
Salut !#CHAR:Chat:Happy
Yo, ça va ?#CHAR:VOUS:Happy
Yep, comme une journée de félin !#CHAR:Chat:Happy
Et toi ?#CHAR:Chat:Happy
Comme une journée de travail !#CHAR:VOUS:Happy
Mouais, ça veut dire bof ça...#CHAR:Chat:Happy
Pas vraiment.#CHAR:VOUS:Happy
Mais ça va mieux en ce moment !#CHAR:VOUS:Happy
Un changement de poste ?#CHAR:Chat:Happy
Nahhh, simplement des gens... différents ?#CHAR:VOUS:Happy
J'ai l'impression que tout le monde est plus joyeux qu'avant.#CHAR:VOUS:Happy
Comme des gens sous euphorie ?#CHAR:Chat:Happy
Plutôt des gens spéciaux, la clientèle est plus la même quoi.#CHAR:VOUS:Happy
Comme passer du coq à l'âne ?#CHAR:Chat:Happy
Sauf que là je passe d'un humain à un robinet.#CHAR:VOUS:Happy
Ça me choque pas !#CHAR:Chat:Happy
Moi non plus !#CHAR:VOUS:Happy
Je crois que je les aime bien ces nouveaux clients.#CHAR:VOUS:Happy
Et toi, t'aimes bien tes nouvelles croquettes ?#CHAR:VOUS:Happy
Pas trop... Elles sont un peu bas de gamme...#CHAR:Chat:Happy
T'es un chat de gouttière, pas de nobles...#CHAR:VOUS:Happy
Oui mais j'ai des papilles ! Comme toi !#CHAR:Chat:Happy
Goûte-les, tu verras.#CHAR:Chat:Happy
J'en suis pas encore là, mais bientôt peut-être.#CHAR:VOUS:Happy
La nouvelle extension hier m'a coûté si cher...#CHAR:VOUS:Happy
Mais ça valait le coup ! Je m'amuse plus qu'avant.#CHAR:VOUS:Happy
Ça fait moins de temps avec moi !#CHAR:Chat:Happy
Et pourtant t'es tout le temps là !#CHAR:VOUS:Happy
Même quand je joue tu viens m'embêter...#CHAR:VOUS:Happy
C'est parce qu'on est inséparables !#CHAR:Chat:Happy
J'imagine oui...#CHAR:VOUS:Happy
Allez, je te reparle ce soir, je vais jouer.#CHAR:VOUS:Happy
~PostFinish()
