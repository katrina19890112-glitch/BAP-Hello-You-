VAR comfortP1 = 10

->mainKnot1

===mainKnot1===
Phrase1-mon cv pnj1
Phrase2 # pnj:client 1
Phrase3 # pnj:client 1
Phrase4-question1 # pnj:client 1
->q1

===q1===
 * 1er choix (bon)
    ~comfortP1 += 20
    reaction de 1er choix( bon! content!)  # pnj:client 1
    {comfortP1 < 5: ->ColereDialogue|->phraseGenegaleSuivant1}
 * 2em choix
    ~comfortP1 += 10
    reaction de 2er choix  # pnj:client 1
    {comfortP1 < 5: ->ColereDialogue|->phraseGenegaleSuivant1}
 * 3em choix
    reaction de 3er choix  # pnj:client 1
    {comfortP1 < 5: ->ColereDialogue|->phraseGenegaleSuivant1}
 * 4em choix (mauvaise)
    reaction de 4er choix( mauvaise! va en colere!)  # pnj:client 1
    ~comfortP1 -= 10
    {comfortP1 < 5: ->ColereDialogue|->phraseGenegaleSuivant1}

===phraseGenegaleSuivant1===
phrase generale suivant 1-1 # pnj:client 1
phrase generale suivant 1-2 # pnj:jouer

-> mainKnot2

===mainKnot2===
Phrase5 # pnj:client 1
Phrase6 # pnj:client 1
Phrase7 # pnj:client 1
Phrase8-question2 # pnj:client 1
->q2

===q2===
 * 1er choix q2 (bon)
    ~comfortP1 += 20
    reaction de 1er choix( bon! content!)  # pnj:client 1
    {comfortP1 < 5: ->ColereDialogue|->phraseGenegaleSuivant2}
 * 2em choix
    ~comfortP1 += 10
    reaction de 2er choix  # pnj:client 1
    {comfortP1 < 5: ->ColereDialogue|->phraseGenegaleSuivant2}
 * 3em choix
    reaction de 3er choix  # pnj:client 1
    {comfortP1 < 5: ->ColereDialogue|->phraseGenegaleSuivant2}
 * 4em choix (mauvaise)
    reaction de 4er choix( mauvaise! va en colere!)  # pnj:client 1
    ~comfortP1 -= 10
    {comfortP1 < 5: ->ColereDialogue|->phraseGenegaleSuivant2}

===phraseGenegaleSuivant2===
phrase generale suivant 2-1 # pnj:client 1
phrase generale suivant 2-2 # pnj:jouer

-> mainKnot3

===mainKnot3===
Phrase5 # pnj:client 1
Phrase6 # pnj:client 1
Phrase7 # pnj:client 1
Phrase8-question2 # pnj:client 1
->q3

===q3===
 * 1er choix q2 (bon)
    ~comfortP1 += 20
    reaction de 1er choix( bon! content!)  # pnj:client 1
    {comfortP1 < 5: ->ColereDialogue|->phraseGenegaleSuivant3}
 * 2em choix
    ~comfortP1 += 10
    reaction de 2er choix  # pnj:client 1
    {comfortP1 < 5: ->ColereDialogue|->phraseGenegaleSuivant3}
 * 3em choix
    reaction de 3er choix  # pnj:client 1
    {comfortP1 < 5: ->ColereDialogue|->phraseGenegaleSuivant3}
 * 4em choix (mauvaise)
    reaction de 4er choix( mauvaise! va en colere!)  # pnj:client 1
    ~comfortP1 -= 10
    {comfortP1 < 5: ->ColereDialogue|->phraseGenegaleSuivant3}

===phraseGenegaleSuivant3===
phrase generale suivant 3-1 # pnj:client 1
phrase generale suivant 3-2 # pnj:jouer
Tes Notes de comfort est{comfortP1}!

-> DONE

===ColereDialogue ===
EXPLOITION! # pnj:client 1
merdre # pnj:jouer

-> DONE

