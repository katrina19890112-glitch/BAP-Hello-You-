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
Aaaaaah !#CHAR:VOUS:Happy
Oui ?#CHAR:Chat:Happy
Ah ! Salut.#CHAR:VOUS:Happy
Je voulais pas te réveiller, désolé...#CHAR:VOUS:Happy
Pas besoin de s'excuser !#CHAR:Chat:Happy
Je dors jamais vraiment.#CHAR:Chat:Happy
C'est vrai ça, tu dors vraiment peu.#CHAR:VOUS:Happy
Surtout depuis que tu me réponds en fait !#CHAR:VOUS:Happy
C'est moi qui te fais rester éveillé ?#CHAR:VOUS:Happy
Je pense pas.#CHAR:Chat:Happy
Ça doit être une coïncidence, penses-y pas trop !#CHAR:Chat:Happy
Mouais, mais ça fait bizarre.#CHAR:VOUS:Happy
Il y a beaucoup de gens qui ont des chats qui parlent ?#CHAR:VOUS:Happy
Je crois oui !#CHAR:Chat:Happy
Mais pourquoi que maintenant ?#CHAR:VOUS:Happy
Hein ?#CHAR:Chat:Happy
Pourquoi tu me parles que maintenant ?#CHAR:VOUS:Happy
Je sais pas moi ! Tu m'en poses des questions...#CHAR:Chat:Happy
Mais c'est bizarre !#CHAR:VOUS:Happy
Après je t'aime bien comme ça.#CHAR:VOUS:Happy
Ça me fait quelqu'un avec qui parler !#CHAR:VOUS:Happy
(Maintenant qu'<b>elle</b> n'est plus là...)#CHAR:VOUS:Happy
Qui ?#CHAR:Chat:Happy
Hein ?#CHAR:VOUS:Happy
Tu parles de qui ?#CHAR:Chat:Happy
Bah de toi !#CHAR:VOUS:Happy
Ah d'ailleurs, je t'ai repris des croquettes !#CHAR:VOUS:Happy
Des mauvaises ?...#CHAR:Chat:Happy
Non ! J'ai pas renouvelé l'abonnement sur le jeu hier soir...#CHAR:VOUS:Happy
Alors j'ai pu t'acheter de meilleures croquettes pour ce mois-ci !#CHAR:VOUS:Happy
Incroyable !#CHAR:Chat:Happy
T'as pas l'air si content...#CHAR:VOUS:Happy
Je m'étais habitué aux anciennes, c'est tout !#CHAR:Chat:Happy
Ahhh...#CHAR:VOUS:Happy
Alors habitue-toi à celles-là.#CHAR:VOUS:Happy
Tu ne mangera plus jamais de mauvaises croquettes !#CHAR:VOUS:Happy
Compris !#CHAR:Chat:Happy
T'auras le double de ronronnement ce soir alors !#CHAR:VOUS:Happy
Content de l'entendre !#CHAR:Chat:Happy
Je vais jouer un peu, prends le temps de manger !#CHAR:VOUS:Happy
~PostFinish()
