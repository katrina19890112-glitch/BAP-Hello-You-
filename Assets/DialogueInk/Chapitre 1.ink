VAR comfort = 3
EXTERNAL ImageAnimation(amount)
EXTERNAL ServiceAnim(amount)
EXTERNAL AnimPerso(amount)
EXTERNAL Timide(amount)
EXTERNAL TimerStart(amount)
EXTERNAL ChangeValue(amount)
EXTERNAL SetComfortThisPNJ(amount)
EXTERNAL HappyPlus()
EXTERNAL SetJaugeMode(amount)

EXTERNAL Boisson(amount)
EXTERNAL ServirBoisson()

EXTERNAL DivideJauge()
EXTERNAL ChangeValue2(amount)
EXTERNAL SetComfortThisPNJ2(amount)
EXTERNAL ChoiceMotion(style, speed, phase)

EXTERNAL TimerCV(amount)
EXTERNAL TimerQuestion(amount)

~TimerCV(10)
~SetJaugeMode(0)
Hello, You ! est un jeu visual novel de choix de dialogues dans lequel le joueur accueille les nouveaux voyageurs qui arrivent sur l’île de Catacoac dans un aéroport.Le gameplay repose sur un jeu de choix et de mémoire : utilisez les informations sur chaque passager pour interagir judicieusement, maintenir sa jauge de confort et le convaincre de rester.Hello, You ! cherche à avoir une ambiance complètement absurde et des situations inédites entre les personnages, dans le but de passer un bon moment sans prise de tête. #CV: 

~SetComfortThisPNJ(comfort)
~TimerStart(60)
~AnimPerso(1)
Excusez moi, j'ai perdu mon journal, est-ce que vous l'aurez vu ? #CHAR:EmoBoy:Sad
Effectivement, tenez il est là ! #CHAR:VOUS:Happy
Merci...#CHAR:EmoBoy:Sad
Dites vous l'avez pas regardé ?#CHAR:EmoBoy:Sad

~ChoiceMotion("1,2,3,4", 1.0, 0.25)
    *Dire la vérité
    ~comfort += 1
    ~ChangeValue(1)
    Oui, désolé, il était par terre et je l'ai ramassé déjà ouvert.#CHAR:VOUS:Happy
    C'est pas grave, j'aime bien votre honnêteté.#CHAR:EmoBoy:Happy
    *Mentir
    ~comfort -= 1
    ~ChangeValue(-1)
    Euuuuh nan pourquoi ? Qui ferait ça ?#CHAR:VOUS:Happy
    Je vous ai vu le lire avant d'arriver...#CHAR:EmoBoy:Sad
    
    *Dire la vérité 2
    ~comfort += 1
    ~ChangeValue(1)
    Oui, désolé, il était par terre et je l'ai ramassé déjà ouvert.#CHAR:VOUS:Happy
    C'est pas grave, j'aime bien votre honnêteté.#CHAR:EmoBoy:Happy    
    *Mentir2 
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

~ChoiceMotion(0, 1.0, 0)
    *Faire une blague malgré votre piètre humour
    ~comfort += 1
    ~ChangeValue(1)
    Qu'est-ce qui est jaune et qui attend ?#CHAR:VOUS:Happy
    Jonathan !#CHAR:VOUS:Happy
    ...#CHAR:EmoBoy:Happy
    c'est#CHAR:EmoBoy:Sad
    LA MEILLEURE BLAGUE QUE J'AI ENTENDU DE MA VIE MDR \|*tombe par terre* +#CHAR:EmoBoy:Happy
    *Abandonner la blague  \->
    ~comfort -= 1
    ~ChangeValue(-1)
    Ok nan elle est pas si drôle que ça...#CHAR:VOUS:Happy
    Ah j'avais quand même envie de l'entendre, toutes les blagues sont bonnes...#CHAR:EmoBoy:Happy

- Okay attendez moi j'en ai une bonne.#CHAR:EmoBoy:Happy
Pourquoi les poissons n'aiment pas Internet ? #CHAR:EmoBoy:Happy
Parce qu'ils ont peur du net.#CHAR:EmoBoy:Happy

    *Bon!!!!!
    ~Boisson(2)
    *Mauvais.
    ~Boisson(-1)
    Ah...#CHAR:EmoBoy:Annoyed
    
- D'ailleurs tu viens de mettre quoi dans mon verre ?#CHAR:VOUS:Happy

    ~TimerQuestion(10)
    *Bon!!!!!
    ~Boisson(2)
    *Mauvais.
    ~Boisson(-1)
    Ah...#CHAR:EmoBoy:Annoyed
    
- C du poison ?#CHAR:VOUS:Happy

    *Bon!!!!!
    ~Boisson(2)
    *Mauvais.
    ~Boisson(-2)
    Ah...#CHAR:EmoBoy:Annoyed
    
- Bon tranquille #CHAR:VOUS:Annoyed

    *Servir!!!!!
    ~ServirBoisson()
    ~ServiceAnim(1)
    Ah...#CHAR:EmoBoy:Annoyed

Par exemple.#CHAR:VOUS:Happy
Moi j'ai l'habitude de regarder pleins de vidéos de Notubers, c'est quand même trop sympa quand genre d'un coup sans que tu te rendes compte, d'un coup ton Notuber préféré fait une vidéo sur ton jeu préféré c'est genre CARRÉMENT TROP BIEN !! Parce que dès que je rentre, bonjour monsieur l'ordinateur devant le p'tit goûter c'est la meilleure chose du monde...#CHAR:VOUS:Happy #OVERTALK:
Par exemple.#CHAR:VOUS:Happy
Par exemple.#CHAR:VOUS:Happy
Par exemple.#CHAR:VOUS:Happy
~ServiceAnim(0)
Par exemple.#CHAR:VOUS:Happy
Par exemple.#CHAR:VOUS:Happy
Par exemple.#CHAR:VOUS:Happy
~AnimPerso(2)


~comfort = 4
~SetComfortThisPNJ(comfort)
~SetJaugeMode(0)

Moi j'ai l'habitude de regarder pleins de vidéos de Notubers, c'est quand même trop sympa quand genre d'un coup sans que tu te rendes compte, d'un coup ton Notuber préféré fait une vidéo sur ton jeu préféré c'est genre CARRÉMENT TROP BIEN !! Parce que dès que je rentre, bonjour monsieur l'ordinateur devant le p'tit goûter c'est la meilleure chose du monde...#CV: 
~AnimPerso(1)
Salut monsieur de l'accueil ! Tu m'aides à réviser ? #CHAR:B:Happy
