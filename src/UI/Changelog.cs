namespace AutoPalace.UI;

/// <summary>
/// This plugin's release notes, shown after an update. Newest first - add a new entry at the top
/// whenever the assembly version in AutoPilgrim.csproj changes.
/// </summary>
public static partial class Changelog
{
    public static readonly Release[] Releases =
    [
        new("0.1.77", "Last stop before 1.0", [
            new(NoteKind.Improved, "From floor 51: when VBM stays in an attack, the bot now walks out after 0.45 seconds instead of at the last moment."),
            new(NoteKind.Fixed, "Shuffling half a yalm to and fro inside an attack no longer counts as leaving it: the bot steps in and walks out."),
            new(NoteKind.Fixed, "The walk away from an attack, or from a monster that blows up as it dies, starts at once instead of waiting seconds for a route."),
            new(NoteKind.Added, "Tanks: the invulnerability goes up when there is no time left to get away from a Huldu (71-74) or a Dreamer (91-98) about to blow up."),
            new(NoteKind.Fixed, "After an Alteration, the bot stopped 10 yalms from the small monsters that die in one hit and turned back. It now walks right up to them."),
            new(NoteKind.Improved, "A Serenity found with the exit already open is kept for the next floor, unless three are held."),
        ]),
        new("0.1.76", "Why it does that", [
            new(NoteKind.Added, "The overlay lists the last five decisions and why: a coffer opened or left, a rest, a dodge, a defensive, a pomander used or kept. What still holds is lit, the rest goes faint. It can be turned off in Settings."),
            new(NoteKind.Added, "The overlay says so when the last Barkbalm is kept for floor 99."),
            new(NoteKind.Added, "The overlay's height can be dragged, and NOW, DANGER and EchoAI fold away with a click on their title. The list of decisions stays in sight."),
            new(NoteKind.Improved, "After a revival nothing new is woken until the Weakness is over, unless you're late. About 4 in 10 fights begun right after getting up ended in another knock-out."),
            new(NoteKind.Fixed, "Tanks: the interrupt goes before the defensives on a room-wide blast such as Quake. Their animations could take up the whole cast."),
            new(NoteKind.Fixed, "A monster asleep in the only corridor to the exit could stop the walk for two minutes. The straight way is now taken when there is no way round."),
            new(NoteKind.Fixed, "Standing still in a doorway with the exit open, the character walked on into the wrong room. It now heads for the exit."),
            new(NoteKind.Fixed, "Ranged jobs kept trying to shoot a monster the game says is out of sight. They now walk round until it shows."),
        ]),
        new("0.1.75", "Stuns", [
            new(NoteKind.Fixed, "Every kind of stun, sleep and petrification is recognised. An unknown one was taken for a wall in the way, and the tries to reach cover were wasted on it."),
            new(NoteKind.Fixed, "A death to an attack without a cast is put down to the monster that landed it, not to one killed earlier on the floor."),
        ]),
        new("0.1.74", "Barkbalm on floor 99", [
            new(NoteKind.Fixed, "Floor 99: when the exit was in sight before the fight, the boss was taken for dead and the whole preparation was skipped, Barkbalm included. The character now prepares as on any other boss."),
            new(NoteKind.Improved, "Floor 99: if the fight starts before the Barkbalm is used, it's used during the fight."),
            new(NoteKind.Fixed, "Attacks slowed by Lethargy: after leaving the area, the character was taken for stuck and walked back into it before it landed. It now waits outside."),
        ]),
        new("0.1.73", "Crowds on floors 81-98", [
            new(NoteKind.Changed, "Title runs, floors 81-98: a Poisonfruit is used as soon as three monsters are on you. It used to wait for low HP, but here most deaths come from full HP. Nobody in the recordings died after using one there."),
            new(NoteKind.Improved, "Passions' Heat (floors 84-86) with no wall to hide behind and no stun ready, and two or more monsters on you: a Poisonfruit is used before it lands, or a tank's invulnerability. Being held still with others hitting ended several runs."),
            new(NoteKind.Fixed, "With the map hidden, the character stopped on its way for monsters it avoids on purpose, and then went to another room, back and forth."),
        ]),
        new("0.1.72", "Bounds of Sin on floor 99", [
            new(NoteKind.Fixed, "Bounds of Sin (the boss of floor 99): on the way out, the character could stop half a yalm short, where the last pillar still reached, and be thrown out of the arena from full HP. Now it goes farther out. Reported by a player."),
        ]),
        new("0.1.71", "Bellows and Passions' Heat", [
            new(NoteKind.Fixed, "Bellows (Invoked Humbaba, floors 86-89) kills and has no marker, so its size wasn't known. The character now gets out of it at once, and tanks use their invulnerability when there's no time to."),
            new(NoteKind.Improved, "Behind a wall from Passions' Heat, the character keeps attacking and using its defensives until 2 seconds before it lands. Stuns, interrupts and the invulnerability go on to the end. It used to stand there doing nothing while other monsters hit it."),
            new(NoteKind.Fixed, "The entrance, the appraiser, the shops and the innkeeper are talked to even when the camera faces another way. The game refused, and the character stood there trying again and again."),
        ]),
        new("0.1.70", "Safer walks between rooms", [
            new(NoteKind.Fixed, "On the way to a hiding place, the character waits for another attack that is about to land across it. After dodging Forward Barrage it could run back through it to hide from Rolling Barrage (Forgiven Corruption, 76-79), and lose most of its HP."),
            new(NoteKind.Fixed, "With nothing left to fight and the Pylon of Passage still closed, the character walks to another room. It now stops as soon as a monster is in sight there, and pulls from a distance. It used to walk right up to the group and wake them all."),
            new(NoteKind.Fixed, "With no room left for one more incense, title runs use one to take the one in a silver coffer. The character walked off before using it, and the coffer was left behind. It now stands still until it's done."),
            new(NoteKind.Improved, "With the Pylon of Passage open, a lone sleeping monster that can't be passed without waking it is pulled from range first, instead of being walked into. Tanks taking packs still walk in. Reported by a player."),
            new(NoteKind.Improved, "Going back and forth against the same wall with nothing to fight in reach, the character goes to another room after 20 seconds, instead of trying the same spot again."),
        ]),
        new("0.1.69", "Tanks in deadly attacks", [
            new(NoteKind.Fixed, "Tanks, from floor 51 on: when BossMod stops just inside an attack on the ground, the character walks out of it by itself in a fight too, as it already did on the other jobs. These attacks can kill a tank at full HP."),
            new(NoteKind.Improved, "In a votive candelabra's form, the character goes somewhere else the second time it runs into the same wall, not the third, so less of the transformation is lost. Reported by a player."),
        ]),
        new("0.1.68", "The boss of floor 10, and incenses kept", [
            new(NoteKind.Fixed, "Ornamental Leafman (floor 10), the boss that ends the most runs: the shrublets come a little faster than a tank's burst comes back. From the fourth or fifth wave the burst came too late to kill them, and using it anyway spoiled the next waves too. Now a burst that would come too late is kept whole for the next wave."),
            new(NoteKind.Improved, "Ornamental Leafman without a Barkbalm: a Mazeroot is used before the pull if you have one, and a Poisonfruit when shrublets are about to enrage or the fight is being lost."),
            new(NoteKind.Changed, "Title runs keep all three incenses. One used to be burnt just to make room for the next. Now one is used only when a silver coffer holds another: a Mazeroot first, then a Poisonfruit, never a Barkbalm."),
            new(NoteKind.Changed, "Title runs: from floor 61 the last Barkbalm is kept for floor 99, whatever happens."),
            new(NoteKind.Improved, "Passions' Heat (Invoked Succubus, floors 84-86): the character goes behind a wall when there is one close enough, where the attack can't reach. Otherwise it stands still, as before."),
            new(NoteKind.Fixed, "A Mazeroot shows the floor's traps, and the plugin now knows: only those are avoided, and no Sight is spent on that floor."),
            new(NoteKind.Improved, "After a Poisonfruit has killed the whole floor, the character may pass a few spots where a trap could be to reach the coffers left, with 80% HP or more. A single one used to be enough to leave them."),
            new(NoteKind.Fixed, "A coffer next to the way out could be left behind without a way to it being looked for, when another coffer had just been given up. Reported by a player."),
            new(NoteKind.Added, "The overlay shows how long the title run has taken so far, next to the floor. Only the time inside counts, not the breaks between sessions."),
            new(NoteKind.Improved, "Viper, Reaper and Samurai use their ranged attack while they wait for a monster to come, or keep away from one on purpose. They used to stand there doing nothing."),
        ]),
        new("0.1.67", "The last boss, floor 99", [
            new(NoteKind.Fixed, "Bounds of Sin (floor 99): the character runs out over the place of the last pillar, the only safe way. On the side away from the bosses it ran between two others, and one of them throws you out of the arena, dead at any HP. It ended a Paladin's climb."),
            new(NoteKind.Fixed, "Drain Aether (floor 99): the character changes puddle for each of the two. It kept the same touch, so one of them always hit and healed a boss."),
            new(NoteKind.Fixed, "Spinelash (floor 99): the character stays on the gold line until the strike. It left a second early, and now and then a window broke and a Vodoriga came out."),
        ]),
        new("0.1.66", "Corners, Pox and Stone Eaters", [
            new(NoteKind.Fixed, "In a fight, a monster close enough to hit but out of sight behind a corner is walked around to. The character could stand there taking hits without fighting back."),
            new(NoteKind.Fixed, "With Accursed Pox, HP doesn't come back by resting: the character no longer stops to wait for it, and uses potions instead."),
            new(NoteKind.Fixed, "Ring-shaped attacks aimed at us, such as the Traverse Stone Eater's Peripheral Lasers (floors 77-79): the character goes to the safe middle at its real size, or out of the ring when that is closer."),
            new(NoteKind.Improved, "Getting out of a cone takes the shortest way out, not always the monster's back, and never through the cone."),
            new(NoteKind.Fixed, "BossMod could stop working while the next floor was loading, and the run stood still until it was reloaded."),
        ]),
        new("0.1.65", "Succubus, Gusion and Humbaba", [
            new(NoteKind.Fixed, "Invoked Succubus (floors 84-86): the character stops 2 seconds before Passions' Heat lands instead of 0.8. A skill used in the last second still set off its debuff, which kills from full HP. It was the most common death on these floors. Reported by a player."),
            new(NoteKind.Fixed, "Invoked Gusion (floors 96-98): after Right Smite or Left Smite, the character crosses to the side already hit before the other half of the room is hit too."),
            new(NoteKind.Improved, "Invoked Humbaba (floors 86-89): ranged jobs walk up to it during Triple and Quadruple Blow, so that getting behind it for Bellows is one step. From a distance there was no time."),
        ]),
        new("0.1.64", "Groups on the way out", [
            new(NoteKind.Fixed, "Two or more monsters asleep halfway to the open exit are now pulled out from range one by one, like those right next to it. The character could walk past them and wake both. For damage dealers and healers, and tanks where they fight one at a time. Reported by a player."),
        ]),
        new("0.1.63", "Safer on the way down", [
            new(NoteKind.Fixed, "Hail of Heels (floors 73-76) hits the same spot four times: getting out of another attack, it now goes round that spot instead of through it."),
            new(NoteKind.Fixed, "Under Temporary Misdirection it now dodges again instead of pulling the monster away: a knock-out on floor 59 came from that."),
            new(NoteKind.Improved, "Tanks that take packs pull apart the monsters by the exit when one of them has to be fought alone."),
            new(NoteKind.Fixed, "Going for a monster asleep on the way to the exit, it could pick it, drop it and pick it again several times a second. The one it chose now stays chosen."),
            new(NoteKind.Fixed, "Running into the same wall again with the exit already open, it now walks to the exit by itself the second time, and one possible trap on the way no longer stops it."),
            new(NoteKind.Improved, "Title runs from floor 71: a spare Haste is used with two or more monsters on you. It used to stay in the bag unless the set ran late."),
            new(NoteKind.Improved, "Warriors, Dark Knights and Gunbreakers on the deep floors kill monsters under a Witching one at a time when there are three or more, so fewer are left when it wears off."),
            new(NoteKind.Fixed, "Moving a fight off the path of a monster that walks about no longer stops working after a few times on the same floor."),
            new(NoteKind.Fixed, "Hidden from one attack while another one is cast on us: it chose a way out but stood still. It now walks out of it."),
            new(NoteKind.Fixed, "Tanks no longer walk up to a monster to interrupt it on floors where abilities are blocked: they go straight to cover."),
        ]),
        new("0.1.62", "Hoards and coffers", [
            new(NoteKind.Fixed, "Monsters that blow up once dead (Orthos Ice Sprite, Huldu and Dreamer in the Traverse): out of reach it could walk back in towards the next monster before the explosion. It now stands still until it is over."),
            new(NoteKind.Fixed, "On its way to the Accursed Hoard it walked past sleeping monsters and only fought once attacked. They are now pulled out from range first, one at a time."),
            new(NoteKind.Fixed, "A revealed Accursed Hoard that went out of sight for a moment, during a fight or around a corner, was taken for dug up and left there. It is now gone back to."),
            new(NoteKind.Added, "Poisonfruit kills the whole floor and opens the exit at once: it now looks for coffers in the rooms left before leaving, with ten minutes to spare in the set."),
            new(NoteKind.Fixed, "Forgiven Doubts (61-64) are invisible until you are close, and were ignored until they leapt at you. Walks, pulls and dodges now keep away from them."),
            new(NoteKind.Fixed, "Maul (Traverse Gnoll, 81-83) kills through walls: it no longer hides from it. The interrupt and the stun are kept for it whatever else is cast, and without them it runs out of its reach."),
            new(NoteKind.Fixed, "81-90 counted as late from the first seconds of the set, so monsters asleep in pairs were not pulled apart and coffers were left."),
            new(NoteKind.Improved, "Tanks too open the gold coffers with no monster next to them before the next pack, up to 30 yalms away."),
            new(NoteKind.Fixed, "With the set running late, a gold coffer right next to us was chosen and then dropped a moment later, and not tried again. It is now opened, before the next fight."),
        ]),
        new("0.1.61", "A clear shot", [
            new(NoteKind.Fixed, "Pulls from range with a corner or something small in the way: it stood there trying to shoot, sometimes twice from the same spot. The game is now asked whether the monster is in sight before stopping, and a refused shot is tried again from closer."),
            new(NoteKind.Fixed, "Two pulled instead of one: a patrol that walked in just as the first shot went at another monster became the new target, and both came. The one already being shot at is now kept."),
            new(NoteKind.Improved, "Everyone but tanks: gold coffers with no monster next to them are opened before the next fight, and so are silver ones. Votive candelabras too, for tanks as well. Ranged jobs shot at the next monster in sight and left up to twice as many shut as tanks."),
            new(NoteKind.Improved, "Votive candelabras are fetched from up to 80 yalms once the Pylon is open, 60 with monsters asleep next to them. It was 45."),
            new(NoteKind.Fixed, "Hoard sacks: with the last one appraised, the appraiser's list could stay open and it kept clicking on it for up to two minutes. It closes it after 3 seconds."),
            new(NoteKind.Improved, "When a fight ends rooms away from where it began, it goes back for the coffers left there: from up to 80 yalms instead of 45, if the way wakes nobody."),
            new(NoteKind.Improved, "Title runs: silver coffers off the way are fetched on every floor while there is room for an incense, when no monster is near them and HP is nearly full. It used to be floors 31-60 only."),
        ]),
        new("0.1.60", "More candelabras", [
            new(NoteKind.Improved, "Votive candelabras with one or two monsters asleep next to them are no longer left dark once the Pylon is open: they are pulled away one by one first, by tanks too. About one candelabra in seven was left that way. From floor 71 only for a single monster, with HP nearly full."),
            new(NoteKind.Fixed, "A gold coffer with a single monster asleep next to it, once the exit is open: when that monster could not be pulled, the same pull was tried again and again. It is now left after the first try."),
        ]),
        new("0.1.59", "The last boss", [
            new(NoteKind.Fixed, "Eminent Grief (floor 99): Abyssal Blaze killed the first Warrior who got there, in the corner where two trails of explosions ended. It now goes straight to the spot no trail reaches, worked out from where the crystals are each time."),
            new(NoteKind.Added, "Eminent Grief and Devoured Eater (floor 99) now go down together: with 10% of HP between them, it changes puddle between their attacks to hit the other one. Too far apart, both hit harder and heal."),
            new(NoteKind.Added, "Vodoriga (floor 99), the adds from broken windows, are killed first."),
            new(NoteKind.Changed, "On a title run the last Barkbalm is kept for floor 99 from the boss of 70 on, unless the set is running late. The bosses of 70 and 80 take a few minutes longer without it, and nobody has died to them."),
            new(NoteKind.Added, "Gold coffers with one or two monsters asleep next to them are no longer left behind once the exit is open: everyone but tanks pulls them away one by one first, with 10 minutes to spare and 70% HP, up to floor 70."),
            new(NoteKind.Fixed, "Ranged pulls: when the game refused the shot because something small was in the way, the same spot was tried again for up to 20 seconds. Now it steps closer."),
        ]),
        new("0.1.58", "The dangerous ones first", [
            new(NoteKind.Improved, "Who dies first: with several monsters on you, the one that hits hardest for the HP it has left. How hard each one hits comes from the fight recordings players share. Two asleep together: the harder one is pulled out first."),
            new(NoteKind.Improved, "Melee, ranged and casters: a patrol walking about in the same room as sleeping monsters is pulled first, before it joins the fight halfway."),
            new(NoteKind.Fixed, "Ranged jobs turning round before a sleeping monster no longer stop in the way of a patrol."),
            new(NoteKind.Improved, "Gold coffers in other rooms, with the exit open and time to spare, are now fetched on every floor, the deepest too, when no monster is near them nor on the way. Runs that reach the hard sets with more pomanders get through them more often."),
            new(NoteKind.Added, "Bard, Machinist and Dancer use Peloton between fights while Sprint is on cooldown."),
            new(NoteKind.Added, "Skills nobody was pressing: Troubadour (Bard), Equilibrium and Shake It Off (Warrior), Bulwark and Divine Veil (Paladin), Dark Missionary (Dark Knight), Heart of Light (Gunbreaker), Manaward (Black Mage), Addle (casters) and Second Wind (melee)."),
        ]),
        new("0.1.57", "The right save slot", [
            new(NoteKind.Fixed, "Continue a run you started yourself: it suggested the slot of the bot's last run even when that run was over, and the game won't open that one. It now suggests the other slot, and a wrong pick can be corrected."),
            new(NoteKind.Fixed, "Going to an inn: the trip could stop in front of the innkeeper and give up instead of asking for the room."),
        ]),
        new("0.1.56", "Home after the run", [
            new(NoteKind.Added, "After a lost title run, or at the end of a run plan, the bot can stop and go home, to an inn you pick or to your Free Company's house. It needs Mapping the Realm. It's new and hasn't been tried in every city yet: if a trip fails, it stays where it is and says so."),
            new(NoteKind.Fixed, "The dungeon's last floor now counts as cleared when you use its exit yourself with the bot running."),
        ]),
        new("0.1.55", "Short steps in boss fights", [
            new(NoteKind.Fixed, "Boss fights: since the last few versions, short dodges made by the plugin could be cancelled as soon as they began."),
        ]),
        new("0.1.54", "Traverse Talos's ring", [
            new(NoteKind.Fixed, "Traverse Talos (61-69): moving a fight away from a patrol or from sleeping monsters could walk you into Subduction, the ring that follows Accelerate "
                + "with no cast bar and kills from full HP. The character now stays put for the dodge until the ring is over."),
        ]),
        new("0.1.53", "Tanks let monsters sleep", [
            new(NoteKind.Fixed, "Tanks: Reprisal no longer goes off with a monster asleep in its reach, which it woke up. Area attacks wait too while two or more sleep in reach. Reported by a player."),
        ]),
        new("0.1.52", "Tanks and crowded rooms", [
            new(NoteKind.Improved, "Tanks from floor 61: with three or more other monsters within 18 yalms, one is pulled out from range and fought away from the rest, instead of "
                + "in the middle of them. If a fight starts there, the tank backs away the way it came. Packs stay as they were. Reported by a player."),
            new(NoteKind.Fixed, "Tanks taking packs: after pulling a mimic from range, they now back away from the others with it."),
        ]),
        new("0.1.51", "Coffers, mimics and altered rooms", [
            new(NoteKind.Improved, "The Korrigans an Alteration makes are killed first: they die in a hit and count for the Pylon like any other monster. Suggested by a player."),
            new(NoteKind.Improved, "Mimics are pulled one at a time from range when others sleep next to them, by tanks too. Reported by a player."),
            new(NoteKind.Fixed, "With three of a pomander held, a coffer's one was sometimes left behind after VBM used one to make room, or for the next fight. Now that coffer comes first. Reported by a player."),
            new(NoteKind.Improved, "The wait for a dead monster's kill to count is only for when the Pylon is close to opening."),
            new(NoteKind.Improved, "Bug reports also carry the log lines from before the last death, unless the game was restarted since."),
        ]),
        new("0.1.50", "Pomanders used by VBM or by hand count", [
            new(NoteKind.Fixed, "A pomander used by hand, or by VBM's own setting to make room for a coffer's, went unnoticed, and a second one could follow for nothing "
                + "(an Intuition for a hoard already shown). Now it counts as used on that floor. Reported by a player."),
        ]),
        new("0.1.49", "Dodging right after a pomander", [
            new(NoteKind.Fixed, "A dodge that started right after a pomander took the short pause it causes for a wall, and gave up the right way out. Reported by a player."),
        ]),
        new("0.1.48", "Clemency, and coffers when late", [
            new(NoteKind.Added, "Paladin: Clemency in a fight, under 50% HP when no instant potion is about to be ready and under 35% in any case. Before, it was "
                + "only cast between fights. Reported by a player."),
            new(NoteKind.Fixed, "Title runs from floor 71, behind schedule: gold coffers were ignored for the rest of the floor, even right next to the way. Now those "
                + "within a few steps are always opened, and those a little farther with 5 minutes or more to spare. Reported by a player."),
            new(NoteKind.Fixed, "Title runs from floor 71: with one coffer guarded by sleeping monsters, the free ones nearby were left too. Now the free gold ones "
                + "are opened, with 5 minutes or more to spare."),
        ]),
        new("0.1.47", "Gold coffers by the way out", [
            new(NoteKind.Fixed, "Title runs from floor 71: with the Pylon open, gold coffers more than about 5 yalms off the way were left behind, "
                + "even with plenty of time in the set. Now they're opened with 5 minutes or more to spare, when nothing is asleep near them. Reported by a player."),
        ]),
        new("0.1.46", "Waiting for the kill to count", [
            new(NoteKind.Fixed, "Monsters that blow up as they die count as killed about 2 seconds later. With the way out still closed, the bot could start "
                + "another fight in between for nothing. Now it waits for that kill to count. Suggested by a player."),
            new(NoteKind.Fixed, "The Raising switch in the pomander settings: turned off, one was still used early on a title run. Now it stays in the bag until HP "
                + "gets low in a fight. Reported by a player."),
            new(NoteKind.Improved, "The pomander settings say what they do, and warn that VBM's own automatic pomanders should be off while the plugin's are on."),
        ]),
        new("0.1.45", "Going up to the Tolba", [
            new(NoteKind.Fixed, "Traverse Tolba (floors 43-46), tanks and melee: while it casts, the bot is meant to walk up and hit it, but it often stopped before it got there and stood waiting. Another part of the plugin cancelled the walk. Now it goes all the way in."),
        ]),
        new("0.1.44", "Shields for four more jobs", [
            new(NoteKind.Added, "Reaper, Summoner, Samurai and Pictomancer now use their own shield in every fight: Arcane Crest, Radiant Aegis, "
                + "Third Eye (Tengentsu) and Tempera Coat. Before, plain attacks never set them off. Asked by a player."),
        ]),
        new("0.1.43", "EchoAI watches the patrols", [
            new(NoteKind.Added, "EchoAI follows the monsters that walk about and learns their rounds on the floor. When one is about to come within reach of a fight with one or two monsters, the fight moves off its path before it joins. The overlay says which one is coming and in how many seconds. A tank taking packs still takes them."),
            new(NoteKind.Fixed, "Moving a fight away from sleeping monsters: once at the quiet spot, VBM could walk you straight back next to them. Now you stay there until the monster has come to you. And the spot is no longer picked next to another monster that sleeps."),
            new(NoteKind.Improved, "When turning off BossModReborn takes some of VBM's functions away, the plugin now says so and how to fix it, instead of only that VBM isn't answering. Reported by a player."),
            new(NoteKind.Improved, "An answer to one of your bug reports is now hard to miss: a pulsing bar across the overlay and the main window, until you click it to read."),
            new(NoteKind.Fixed, "With Mapping the Realm, on the first floor with a new layout VBM could be without a map of the walls for half a minute, and get stuck on the rocks in the middle of rooms. Now it waits for the floor to be in place, and tries again sooner. Reported by a player."),
        ]),
        new("0.1.42", "Let them sleep", [
            new(NoteKind.Added, "Cinematic camera: twelve new shots. Zooms out and in, from the floor up, straight down; in a fight what the monster sees, over its shoulder, a duel from the side; on a boss its entrance, the whole room from above and one for the victory."),
            new(NoteKind.Fixed, "Tanks: with one or two monsters on you, area attacks could wake others sleeping right next to the fight, most of all a Warrior's under Raw Intuition or Bloodwhetting. Now they hit one at a time there, unless the plan has room for the ones asleep. Reported by a player."),
        ]),
        new("0.1.41", "The camera follows the run", [
            new(NoteKind.Fixed, "The cinematic camera's key works only while this plugin is running, and the camera goes off when the run ends. With the same key set in several of the plugins, one that wasn't playing could answer."),
        ]),
        new("0.1.40", "Straight out of attacks", [
            new(NoteKind.Fixed, "With Mapping the Realm, a short step out of an attack could turn into a jump: it backed up into the attack for the run-up first. Now, with nothing in the way, it walks straight out."),
        ]),
        new("0.1.39", "The gold next to the silver", [
            new(NoteKind.Fixed, "With the aetherpool at 99/99 silver coffers are left, but while one was the closest, the gold ones nearby were skipped too, even one it was already walking to. Now the free gold ones are opened. Reported by a player."),
        ]),
        new("0.1.38", "Cinematic camera", [
            new(NoteKind.Added, "Cinematic camera: pick a key in Settings, BossMod and feedback, and press it to film the bot. The camera cuts between seven kinds of shot. The interface goes away: what's left is the fight's numbers, your HP and the target's, and a panel with what the bot is doing. The key again brings everything back. It changes only the picture, not how the bot plays."),
            new(NoteKind.Fixed, "With Mapping the Realm doing the walking, it could run into the wall beside a door and stay there. The map of the walls we draw for VBM showed the sides of a doorway as open ground: now only its middle is, and VBM goes through there. Reported by a player."),
            new(NoteKind.Fixed, "Maps already drawn that way are drawn again on their own, once, the first time you're on those floors. VBM uses the new one from the next time you enter."),
            new(NoteKind.Fixed, "The rooms of floors 41 to 80 were taken for too large to be one floor, so VBM never got a map of their walls from Mapping the Realm."),
        ]),
        new("0.1.37", "A room of mimics", [
            new(NoteKind.Changed, "The pomander of Alteration was never used, so with three held the next one stayed in its coffer. On title runs one of three is now used when the next floor is among floors up to 58: it turns one room there into mimics or mandragoras. Never before a boss, never with a Flight or a Devotion, and not when the set runs late."),
            new(NoteKind.Improved, "On a floor changed that way a Fortune goes first, so the mimics can leave coffers."),
            new(NoteKind.Improved, "Tanks pull nothing more in while they fight a mimic."),
            new(NoteKind.Improved, "The mandragoras an Alteration makes never attack first, so it no longer goes round them or counts them as guards."),
        ]),
        new("0.1.36", "One at a time down there", [
            new(NoteKind.Changed, "Tanks now always fight one monster at a time from floor 71, however many defensives are ready. In the recorded runs packs there were no faster per monster, and with four or more on them tanks often died. With the Anointed effect of a candelabra they still take packs."),
        ]),
        new("0.1.35", "Everyone's burst for the shrublets", [
            new(NoteKind.Improved, "The Ornamental Leafman (floor 10) is the boss that kills the most runs: its shrublets enrage if they aren't dead by the end of Leafmash. Warrior and Machinist already kept their burst for them; now every job but White Mage and Scholar does, so it no longer goes off on the boss seconds before they can be hit."),
            new(NoteKind.Fixed, "Turned into a mudball or a bomb, it went to light the floor's candelabra and stood there trying, which no form can do. It now goes on to the next monster, and lights it in its own shape once the Pylon is open."),
        ]),
        new("0.1.34", "The next room's gold", [
            new(NoteKind.Improved, "About a quarter of the gold coffers were in rooms it never walked into. With the exit open and at least 10 minutes to spare, it now fetches the free ones close by, for more pomanders. Only when no monster is asleep around them or on the way, and no possible trap either. Up to floor 60. Suggested by a player."),
            new(NoteKind.Improved, "With three pomanders of Witching the next one stays in its coffer, and on many floors it held three without using any. Holding three, it now uses one on two monsters instead of waiting for three. Not while a tank takes packs. Suggested by a player."),
            new(NoteKind.Changed, "Mapping the Realm (2.0 or later) now does the walking in place of vnavmesh. Install it, then turn vnavmesh off: the setup guide has its repository and reminds you when both are on. If you only have vnavmesh, everything works as before."),
            new(NoteKind.Added, "VBM draws the walls and pillars of a floor with vnavmesh, and without it would walk into them. With Mapping the Realm, the plugin now draws that map for it."),
            new(NoteKind.Added, "A badge in the overlay tells what walks and whether the ground here is ready (its mesh), still being built or missing."),
            new(NoteKind.Fixed, "On the way to the open exit, a walk cut short by a fight counted as being stuck. After three of them it could stand still for up to a minute."),
        ]),
        new("0.1.33", "Quiet feet", [
            new(NoteKind.Improved, "Monsters that hear: it walked past them until a fight began, then ran and woke them too. Now it keeps walking near them in a fight as well, and runs as soon as a monster casts, there's something to get away from, or HP is under 50%. Not for tanks taking packs. Reported by a player."),
            new(NoteKind.Improved, "The last pomander of Strength was kept for the boss even with the set about to run out. With seven minutes left and the boss not reached, it is used at once: it lasts to the end of the set. Suggested by a player."),
        ]),
        new("0.1.32", "Gold after getting stuck", [
            new(NoteKind.Fixed, "Getting stuck near a coffer switched off all the coffers of that floor, gold ones in other rooms included. Now only those within 20 yalms of that spot are left, and the others we come by are opened. Reported by a player."),
        ]),
        new("0.1.31", "A burst for the shrublets", [
            new(NoteKind.Fixed, "Machinist against the Ornamental Leafman (floor 10): the tools, the Queen and Hypercharge went off on the boss seconds before its shrublets appeared, and the ones left alive enraged and killed. Now they're kept for the shrublets, as a Warrior's burst already was."),
        ]),
        new("0.1.30", "The other way round", [
            new(NoteKind.Fixed, "Floors 76-79 and 86-89: Forgiven Corruption's Rolling Barrage and Invoked Baal's Incinerating Lahar kill from full HP, 45 yalms all around, and are cast while nobody fights them. The plugin didn't know them. Now it hides behind a wall, and with none in reach it pulls the caster, which ends the attack."),
            new(NoteKind.Fixed, "Damage dealers and healers: when pulling one monster out of a group from range failed, it walked into the group instead. Now it stays out, and Machinist, Bard and Dancer send the first shot themselves when VBM doesn't."),
            new(NoteKind.Improved, "Big groups, such as treasure rooms: when one monster can't be pulled out on its own, it tries from a tighter spot and then another monster of the group, before anyone walks in among them. Reported by a player."),
            new(NoteKind.Fixed, "In a room with a block in the middle and possible traps all along one side, it stood there and then walked over them. Now it looks for the way round the other side first, up to 40 yalms longer, as long as that wakes no more monsters. Reported by a player."),
            new(NoteKind.Improved, "Resting, or waiting out a trap's debuff, with a monster close by: it goes to a quiet spot first, and moves again when one comes along. Reported by a player."),
        ]),
        new("0.1.29", "Time for gold", [
            new(NoteKind.Improved, "Gold coffers with the way out open: a longer walk for them, up to 50 yalms instead of 25, before the deep floors and with 10 minutes or more to spare in the set. Still not with monsters asleep around them or on the way. Suggested by a player."),
        ]),
        new("0.1.28", "Not when you're nearly out", [
            new(NoteKind.Fixed, "Tanks: an attack to run or hide from (the Orthos Kelpie's Bloody Puddle, the Heavenly Naga's Baleful Roar) used the invulnerability two seconds before it landed, even when you were about to get out of it. Now it's kept if you get there in time. Reported by a player."),
        ]),
        new("0.1.27", "Eyes on the target", [
            new(NoteKind.Fixed, "Every job but the tanks: skills that hit several monsters could go off at two sleeping ones up to 25 yalms away instead of at the target, and wake both. Machinist above all, with Checkmate and Double Check. Off the boss floors they now always go at the target."),
            new(NoteKind.Fixed, "Every job but the tanks: in a fight with one monster, a dodge could bring a sleeping one closer, and the next shot went to it. Now the target stays the same until it's dead."),
            new(NoteKind.Fixed, "With three of a pomander already, one is used to take the coffer's. About one time in ten the coffer was then left, because the way out had opened or a monster attacked. Now we go back for it, and none is used for a coffer we can't get back to. Reported by a player."),
        ]),
        new("0.1.26", "Your run, continued", [
            new(NoteKind.Added, "Continue a solo run you started yourself: in the main window, pick its floor and save slot and it becomes the title run. Suggested by a player."),
            new(NoteKind.Fixed, "Started inside a run of yours, the plugin began a new attempt after the set and could reset a save slot. Now it stops there and leaves both saves alone."),
            new(NoteKind.Fixed, "A Pomander of Steel was used for low HP with the last monster already dying. Now it's kept when the fight is about to end, unless HP is under 25%. Reported by a player."),
        ]),
        new("0.1.25", "Let them sleep", [
            new(NoteKind.Fixed, "Machinist: a skill that splashes could still wake a monster next to the target: the hold came late and ended as the target walked away. Now it covers everything on you and lasts 2 seconds longer."),
        ]),
        new("0.1.24", "No coffer left behind", [
            new(NoteKind.Fixed, "Every job but the tanks: with one coffer left alone because monsters sleep around it, the free ones nearby were left too. Now they're opened."),
            new(NoteKind.Fixed, "Machinist: Checkmate, Double Check and Ricochet splash around the target and woke who slept next to it. They wait until nobody does."),
        ]),
        new("0.1.23", "The Warrior's big hits", [
            new(NoteKind.Fixed, "Warrior: Primal Rend was kept to its last seconds, so off the bosses it was lost about half the time, and Primal Ruination with it. Now they go as soon as they're ready next to the target, still never over a possible trap or under an attack about to land."),
            new(NoteKind.Fixed, "Passions' Heat (84-86): an attack that starts just as we stop for it, like the Traverse Cama's Claw and Tail, kills. Now we get out of it first, and a tank still in it uses the invulnerability before the debuff lands."),
        ]),
        new("0.1.22", "A card, not a window", [
            new(NoteKind.Improved, "What's new after an update is now a small card in the bottom right corner that leaves by itself, never in a fight. Settings, After an update: the card, the full window, or nothing. Suggested by a player."),
            new(NoteKind.Fixed, "With a required plugin missing, the main window opened at every login. Now the card says which one, and the window opens only if you ask."),
            new(NoteKind.Improved, "An attack that throws you or draws you in, with a known or possible trap on the way: Arm's Length or Surecast goes up just before it lands, if ready."),
        ]),
        new("0.1.21", "Out first, then the pomander", [
            new(NoteKind.Fixed, "Using a pomander roots you for about a second and a half, and it could happen in the middle of a dodge, with the attack about to land. Now it waits until you're out."),
            new(NoteKind.Improved, "A death is put down to the attack that really landed, so the right one is learned from."),
        ]),
        new("0.1.20", "Let them sleep", [
            new(NoteKind.Fixed, "Dodging and backing away from a pack wake fewer monsters: it turns back sooner when it nears sleeping ones, and takes the quieter way out of an attack when there's time."),
            new(NoteKind.Improved, "EchoAI's part of the overlay is calmer: a smooth line that turns red only from 30% risk, and a window that no longer changes height during fights."),
            new(NoteKind.Improved, "When EchoAI sees danger, a tank's short defensive and a spare instant potion can go in a little sooner. It's a small help, and it's still learning."),
        ]),
        new("0.1.19", "Around the traps, in a fight too", [
            new(NoteKind.Fixed, "In a fight, a monster behind possible traps: the way around them was found but never walked, and it kept throwing ranged attacks from where it stood. Now it walks there. Reported by a player."),
            new(NoteKind.Improved, "Fight recordings say where an attack is aimed and when a monster is stunned, asleep, bound or slowed, and no longer count damage given back to a monster as damage to you."),
        ]),
        new("0.1.18", "The short way out", [
            new(NoteKind.Fixed, "A dodge could leave a safe spot and run through the attack to get behind the monster. With no time for that it now takes the nearest way out."),
            new(NoteKind.Fixed, "Tanks, boss 10: the invulnerability no longer goes up half a second after another big defensive. Used up like that, it was missing at the end of the fight."),
            new(NoteKind.Fixed, "Passions' Heat (84-86): if another attack is about to land on you, it gets out of that first and only then stands still. Reported by a player."),
            new(NoteKind.Improved, "Tanks fight an Invoked Succubus or Humbaba alone: never pulled in as an extra, and nothing else pulled in while one is on you. Reported by a player."),
            new(NoteKind.Improved, "Tanks, floors 61-70: still inside an area as it lands, under 85% HP, the invulnerability goes up in the last second."),
        ]),
        new("0.1.17", "Feet on the ground", [
            new(NoteKind.Improved, "Traverse Rider (81-85): Arm's Length is kept for Valfodr, which throws you up to three times in a row, and goes up as the cast ends. Reported by a player."),
            new(NoteKind.Improved, "Tanks fight a Traverse Rider alone: it's never pulled in as an extra, and nothing else is pulled in while one is on you. Reported by a player."),
        ]),
        new("0.1.16", "Four kicks, not one", [
            new(NoteKind.Fixed, "Hail of Heels (Forgiven Arrogance) hits four times, but only the first was dodged: it now stays out of the way until the last one, during other dodges too. Reported by a player."),
            new(NoteKind.Improved, "Before floor 70, two Pomanders of Flight are saved up for the deep floors, where they save the most time. Suggested by a player."),
        ]),
        new("0.1.15", "Idle hands", [
            new(NoteKind.Fixed, "Warrior, on bosses: out of reach under Inner Release it stood there doing nothing. It now throws its axe until it's back in. Reported by a player."),
            new(NoteKind.Improved, "Forgiven Spite (72-75): a tank never pulls it in as an extra, and pulls nothing in while it's on you. Reported by a player."),
        ]),
        new("0.1.14", "Watch your step", [
            new(NoteKind.Fixed, "A walk to the next room could end right on a known trap: it now ends clear of them. Reported by a player."),
            new(NoteKind.Improved, "Two attacks at once: the narrow safe place between them is found sooner."),
            new(NoteKind.Improved, "Floors 61-70: Pilgrim's Potions go in sooner, as from 71: under 75% HP with three or more on you, about 67% with two, 50% with one, as long as enough are left for the set."),
        ]),
        new("0.1.13", "Notes for EchoAI", [
            new(NoteKind.Added, "Fight recordings also hold what the plugin chose to do and what it had at that moment, for EchoAI to learn from. EchoAI still only watches. Settings turn the recordings off."),
        ]),
        new("0.1.12", "Not without Holmgang", [
            new(NoteKind.Improved, "Tanks, from floor 71: still inside an area as it lands, the invulnerability goes up in the last second, whatever HP is left."),
            new(NoteKind.Fixed, "Stopped by something solid on the way out of a cone (Dark II, 81-83): another way out instead of pushing against it."),
        ]),
        new("0.1.11", "Through the door", [
            new(NoteKind.Fixed, "Standing still in the opening between two rooms: after five seconds it walks on into the room it was coming to."),
            new(NoteKind.Fixed, "Getting stuck no longer makes it leave every coffer on the floor, only when one is near enough to be the cause."),
            new(NoteKind.Fixed, "Two attacks at once: it no longer steps back into the first one, about to land, to leave the second."),
            new(NoteKind.Fixed, "Thrown by a knockback in the middle of a dodge (Flinging Charge, 77): a new way out from where it lands."),
        ]),
        new("0.1.10", "By candlelight", [
            new(NoteKind.Fixed, "Votive candelabras: it stands still from the moment the lighting starts, instead of interrupting it with another step."),
            new(NoteKind.Added, "A form given by a candelabra is dropped once the Pylon is open, to open a gold coffer or a useful silver one close by."),
            new(NoteKind.Fixed, "Standing in a doorway with no trap around: it walks on to another monster or to the open Pylon the first time, instead of coming back to the same spot."),
        ]),
        new("0.1.9", "Don't move", [
            new(NoteKind.Fixed, "Passions' Heat (Invoked Succubus, 84-86): it stands perfectly still, with no target and no action, until the debuff that kills whoever moves is gone."),
            new(NoteKind.Fixed, "Maul (Traverse Gnoll, 81-83): the interrupt is kept ready for it, and a tank's invulnerability goes up behind a wall too."),
        ]),
        new("0.1.8", "Lessons from your reports", [
            new(NoteKind.Fixed, "A gaze and a ground attack together: it no longer looks away so long that the other one lands."),
            new(NoteKind.Fixed, "An open exit behind possible traps: from 90% HP it walks out instead of waiting for minutes."),
            new(NoteKind.Improved, "Tanks under Amnesia leave coffers with three or more monsters asleep around them."),
        ]),
        new("0.1.7", "Out of the dead ends", [
            new(NoteKind.Fixed, "Walking back and forth in one spot with possible traps on every way out: it gets out at once instead of starting over (thanks to a player's report)."),
            new(NoteKind.Fixed, "Answers to bug reports also reach those who sent them from an older version."),
        ]),
        new("0.1.6", "The dev has responded", [
            new(NoteKind.Added, "Answers to your bug reports: when there is one, \"The dev has responded\" shows in the overlay and the main window. Click it to read the answer and where your report stands."),
        ]),
        new("0.1.5", "Front, then behind", [
            new(NoteKind.Fixed, "Creeping Combination and Poison Pollen Pair: the second cone, behind the monster, is dodged too."),
            new(NoteKind.Fixed, "The HP you lose when a trap's transformation wears off is no longer blamed on a monster."),
        ]),
        new("0.1.4", "Out of the quicksand", [
            new(NoteKind.Fixed, "Ogbunabali (floor 50): always back on a rock before the quicksand kills."),
            new(NoteKind.Fixed, "Bosses: tanks and melee no longer hold on to the boss for too long before moving to safety."),
            new(NoteKind.Improved, "Getting behind a monster no longer leads into another one's attack."),
            new(NoteKind.Fixed, "Circles that fall on the ground are left by their own middle, not the caster's."),
            new(NoteKind.Fixed, "The ally called by an incense is no longer counted as a monster, and nothing is learned from its spells."),
        ]),
        new("0.1.3", "Better dodges, safer tanks", [
            new(NoteKind.Improved, "Ornamental Leafman (floor 10): Barkbalm, Steel, Strength and the Warrior's burst are used so its adds die before they enrage."),
            new(NoteKind.Fixed, "Floors with a hidden map no longer stop the run."),
            new(NoteKind.Improved, "Votive candelabras are lit on deep floors too, once the monsters asleep next to them are dead."),
            new(NoteKind.Improved, "The bot moves away from monsters that blow up once dead."),
            new(NoteKind.Fixed, "Tanks use their upgraded defensives past level 82 and 92."),
            new(NoteKind.Fixed, "Warriors no longer leap over a possible trap with Primal Rend."),
            new(NoteKind.Improved, "Tanks pull smaller packs from floor 61, where monsters hit much harder."),
            new(NoteKind.Improved, "Regeneration potions from floor 71 are only used when the fight hurts."),
            new(NoteKind.Fixed, "Attacks that come in two parts: the bot no longer walks back in before the second one lands."),
            new(NoteKind.Improved, "When two attacks overlap, it picks the way out that is clear of both, or stuns one of them."),
            new(NoteKind.Improved, "Bosses up to floor 50: tanks and melee keep hitting until it's really time to move."),
            new(NoteKind.Improved, "Interrupts and stuns are saved for the attacks that need them, and only used in reach."),
            new(NoteKind.Fixed, "No more waiting in an empty room when possible traps surround the way on."),
            new(NoteKind.Fixed, "A trip out for potions always comes back with some."),
        ]),
        new("0.1.2", "Better footwork, fewer lost coffers", [
            new(NoteKind.Fixed, "Traverse Antlion (floors 47-49): the bot stays out of the way when its charge comes back."),
            new(NoteKind.Improved, "Traverse Tolba (floors 43-46): fought one at a time and from range, up close only while it casts or is witched."),
            new(NoteKind.Improved, "Tanks pull bigger packs while the anointed buff heals them."),
            new(NoteKind.Fixed, "Some cone attacks were taken for blasts all around: the bot now gets behind them."),
            new(NoteKind.Fixed, "The end of a run: the last floor counts as cleared as soon as its exit is used, and the duty is never left while the next floor is still loading."),
            new(NoteKind.Improved, "After the boss of floor 99 the bot looks harder for the way on to 100, where the run is completed."),
            new(NoteKind.Fixed, "A cone and a wide blast cast at the same time: the bot walks once to a spot safe from both, instead of turning back and forth between the two."),
            new(NoteKind.Fixed, "Coffers: some were given up without even a look, after another one couldn't be reached. Each coffer now gets its own try."),
            new(NoteKind.Improved, "A coffer waiting for a pomander to be used is opened before stopping to eat, and an empty room is left at once."),
            new(NoteKind.Improved, "Attacks that hit one half of the room and then the other: the bot takes the free side and crosses over for the second half."),
            new(NoteKind.Fixed, "Where the walking map has a gap, the bot walks straight on past it instead of standing there."),
        ]),
        new("0.1.1", "Tell us what went wrong", [
            new(NoteKind.Added, "\"Report a bug\", in the overlay and in Diagnostics: tell us what went wrong without leaving the game. The plugin's log goes with it unless you leave it out, without your character's name. Every report is read."),
            new(NoteKind.Improved, "Tomestones: if Knightshopper hasn't been told to buy for this plugin, the settings and the start of a run say so and show where to allow it."),
        ]),
        new("0.1.0", "Pilgrim's Traverse", [
            new(NoteKind.Added, "Pilgrim's Traverse solo, floors 1 to 100, on the same core as AutoPalace, AutoOrthos and AutoHeaven."),
            new(NoteKind.Added, "Vanthau's menus, save slots, every floor and boss, and the trip back for the next set, with one button. A finished save is reset on its own."),
            new(NoteKind.Added, "Its own rules for pomanders and incense, used where they decide a fight and not just to empty a slot."),
            new(NoteKind.Added, "Votive candelabras: when the way is safe, the bot walks up to one and lights it for the next floor. The overlay shows the effect."),
            new(NoteKind.Added, "Pilgrim's Potions bought from Ose Wyd between sets when fewer than 20 are left, and Ultra-Potions drunk as they drop."),
        ]),
    ];
}
