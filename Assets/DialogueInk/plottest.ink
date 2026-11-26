VAR comfort = 3
EXTERNAL ChangeImage(amount)
EXTERNAL AnimPerso(amount)
EXTERNAL Timide(amount)
EXTERNAL ChangeValue(amount)
EXTERNAL SetComfortThisPNJ(amount)
EXTERNAL HappyPlus()
EXTERNAL SetJaugeMode(amount)

EXTERNAL DivideJauge()
EXTERNAL ChangeValue2(amount)
EXTERNAL SetComfortThisPNJ2(amount)

~SetComfortThisPNJ(comfort)
Hello, You ! est un jeu visual novel de choix de dialogues dans lequel le joueur accueille les nouveaux voyageurs qui arrivent sur l’île de Catacoac dans un aéroport.Le gameplay repose sur un jeu de choix et de mémoire : utilisez les informations sur chaque passager pour interagir judicieusement, maintenir sa jauge de confort et le convaincre de rester.Hello, You ! cherche à avoir une ambiance complètement absurde et des situations inédites entre les personnages, dans le but de passer un bon moment sans prise de tête. #CV:
~AnimPerso(1)
Phrase2 pour test plus longue et longue et longue et longue uzefiuzifhz euifizefihzefhzefi zefhuizehfihzeifhzu efhzhifuizhefihzfihzuifh izhefuhzefh zuifhuizhfuiz hfuizfuizf izhfhzhfuhzifzifh ziufufzihfu iezhfizhfuihfu izuiezuiz fuiizuifz uifzifzfuifhzhf uizfui hzufhzuihfizhuif #CHAR:A:Happy 
~ChangeImage(1)
Phrase3 pour test plus longue et longue et longue et longue #CHAR:VOUS:Happy 
~ChangeImage(0)
Phrase4-question1 #CHAR:A:Happy 
~ChangeImage(2)
 * 1er choix (bon)
    reaction de 1er choix( bon! content!)  #CHAR:A:Happy 
    {comfort < 1: ->ColereDialogue|->phraseGenegaleSuivant1}
 * 2em choix (bon)
    reaction de 2er choix  #CHAR:A:Happy 
    {comfort < 1: ->ColereDialogue|->phraseGenegaleSuivant1}
 * 3em choix (bon)
    reaction de 3er choix  #CHAR:A:Happy 
    {comfort < 1: ->ColereDialogue|->phraseGenegaleSuivant1}
 * 4em choix (mauvaise)
     ~comfort -= 2
    ~ChangeValue(-2)
    reaction de 4er choix( mauvaise! )  #CHAR:A:CloseEye
    {comfort < 1: ->ColereDialogue|->phraseGenegaleSuivant1}

===phraseGenegaleSuivant1===
phrase generale suivant 1-1 #CHAR:A:Happy 
~ChangeImage(0)
~Timide(1)
phrase generale suivant 1-2 #CHAR:A:Happy 
Phrase5 #CHAR:A:Sad 
Phrase6 #CHAR:A:Sad
~ChangeImage(3)
Phrase7 #CHAR:A:Sad
~Timide(0)
Phrase8-question2 #CHAR:A:Sad
~ChangeImage(0)
 * 1er choix q2 (bon)
    reaction de 1er choix( bon! content!)  #CHAR:A:Happy 
    {comfort < 1: ->ColereDialogue|->phraseGenegaleSuivant2}
 * 2em choix (bon)
    reaction de 2er choix  #CHAR:A:Happy 
    {comfort < 1: ->ColereDialogue|->phraseGenegaleSuivant2}
 * 3em choix (bon)
    reaction de 3er choix  #CHAR:A:Happy 
    {comfort < 1: ->ColereDialogue|->phraseGenegaleSuivant2}
 * 4em choix (mauvaise)
     ~comfort -= 1
    ~ChangeValue(-1)
    reaction de 4er choix( mauvaise! va en colere!)  #CHAR:A:Sad
    {comfort < 1: ->ColereDialogue|->phraseGenegaleSuivant2}
===phraseGenegaleSuivant2===
Phrase9 #CHAR:A:Sad
Phrase10 #CHAR:A:Annoyed 
Phrase11 #CHAR:A:Annoyed
Phrase12-question3 #CHAR:A:Happy 
 * 1er choix q2 (bon)
    reaction de 1er choix( bon! content!)  #CHAR:A:Happy
    {comfort < 1: ->ColereDialogue|->phraseGenegaleSuivant3}
 * 2em choix
    reaction de 2er choix  #CHAR:A:Happy
    {comfort < 1: ->ColereDialogue|->phraseGenegaleSuivant3}
 * 3em choix
    reaction de 3er choix #CHAR:A:Happy
    {comfort < 1: ->ColereDialogue|->phraseGenegaleSuivant3}
 * 4em choix (mauvaise)
     ~comfort -= 1
    ~ChangeValue(-1)
    reaction de 4er choix( mauvaise! va en colere!)  #CHAR:A:CloseEye
    {comfort < 1: ->ColereDialogue|->phraseGenegaleSuivant3}

===phraseGenegaleSuivant3===
phrase generale suivant 3-1 #CHAR:B:Happy
phrase generale suivant 3-2 #CHAR:A:Happy 
{ comfort > 0: 
    ~ HappyPlus() 
}
~AnimPerso(2)
Tes Notes de comfort est{comfort}!
JE SUIS 2EM PNJ！！Change le jauge manuellemment pour test #CV:#CHAR:B:Happy

~AnimPerso(1)
phrase generale suivant 4-1 #CHAR:B:Happy
phrase generale suivant 4-2 #CHAR:B:Happy 
~AnimPerso(2)
~comfort = 2
~SetComfortThisPNJ(comfort)
#FX:ShowJauge
Change le jauge manuellemment pour test #CHAR:B:Happy 
Tes Notes de comfort est{comfort}! #CHAR:A:Happy 
{ comfort > 0: 
    ~ HappyPlus() 
}

-> DONE

===ColereDialogue ===
EXPLOITION!merdre #CHAR:A:Happy #FX:Explosion
JE SUIS 2EM PNJ！！Change le jauge manuellemment pour test #CV:

~comfort = 2
~SetComfortThisPNJ(comfort)
#FX:ShowJauge
Change le jauge manuellemment pour test #CHAR:B:Happy 
Default comfort pour 2em PNJ est{comfort}! #CHAR:B:Happy 


-> DONE

