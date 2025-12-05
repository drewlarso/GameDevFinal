CombatManager
	init combat
	track the current state
	transition between states
	check win/lose conditions
	clean up when combat ends
Combatant
    health
    name
    handle click
    call death event
PlayerTurnController
    start player turn
    wait for cards to be selected
    wait for target to be selected
    play animation and deal damage
EnemyTurnController
    start enemy turn
    pick random hand type
    play animation and deal damage
DeckManager
    init deck
    shuffle
    draw
Card
    rank, suit
    tostring
PokerHandEvaluator
    evaluate a given list of cards
    evaluate the points a player gets from a hand
HandManager
    contains 10 cards in your hand
    handles selected cards
    sorts hand based on sort type
CardDisplay
    show 10 cards
    have buttons to change sort type
    click cards to select them
CombatUIController
    enable/disable submit,discard,attack buttons
    talk with combatmanager when buttons are pressed