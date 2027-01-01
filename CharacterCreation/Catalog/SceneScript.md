# Scene Script

The guided route's thirteen scenes, written as content for a later pass to turn into catalog code. This file replaces
the questionnaire (Your Family, Your Childhood, Your Education, Idioms, Your Early Adulthood, The Turning Point,
Reason for Adventuring, Your Age) with scenes. Nothing here is a form to fill in, but every prompt is asked as a plain direct question and every option title is a plain answer to it. Everything here is
inferred from what they say about a life.

## The four forms

A run that asks the same shape of question thirteen times is a questionnaire with better prose on it. Every scene
takes one of four forms, and the set is closed: a scene that is none of them is a defect, and two scenes of the same
form that read as one menu reworded are the same defect.

| Form | What the scene does | What the player is choosing | Scenes | Count |
|---|---|---|---|---|
| C | A judgment about other people: the scene names a person or a room and asks who was in the wrong | A side | 2, 5, 8, 10 | 4 |
| E | What was said about you, overheard, by people who did not know you could hear | Somebody else's verdict on them | 4, 7, 9, 13 | 4 |
| A | A plain question with no fiction around it | A fact about their life | 1, 6, 12 | 3 |
| D | An object that came out of something and is still in their kit | A thing | 3, 11 | 2 |

C and E carry the run. A is the change of pace, and states plainly what the fiction elsewhere leaves implied. D is
used only where the scene is genuinely about objects, and both D scenes exist to put something in the player's hands
that no other scene would have produced: the fire decides what came out of the household, the windfall decides what
was bought with the one sum they ever held at once.

Each C scene judges a different kind of person, so the four cannot blur into each other: family (2), the man who made
you (5), power (8), a patron (10). Each E scene has a different room talking: the village (4), the men you served
with (7), the town you worked in (9), strangers (13).

## How to read this

Each scene carries an id, its form letter, the information targets it serves, a severity, a title, a prompt of one plain
direct sentence, and a stage direction. Each option carries an id, a title, prose shown on selection, one plain line on what
it reveals, and its consequences.

A prompt or a piece of prose may be written more than once, for lives a named state holds of:

```
**Prompt when `the-life-had-no-house`:** ...
**Prose when `the-life-buried-the-father`:** ...
```

The label in backticks names the state, the catalog carries the predicate that reads it, and the first label whose
state holds wins; a life no label holds of reads the plain `**Prompt:**` or `**Prose:**` above them. The labels and
their order are transcribed into `SceneCatalog.cs` and `SceneCatalogTests` compares the two lists, so a variant added
on one side and not the other fails the run.

Seven targets are covered across the thirteen:

| Target | What it decides | Scenes |
|---|---|---|
| Origins | Social access, who already knows your name, starting means | 1, 2, 3 |
| Inclination | What they reach for by preference | 2, 3, 4 |
| Schooling | Which circles they can move in | 4, 5 |
| Mastery | What they actually got good at, which outweighs inclination | 6, 7 |
| Hinge | The change in how they see the world | 8, 9 |
| Intent | Why they are doing any of this | 9, 10, 11 |
| Seasoning | Specialist against generalist, and how long it took | 12, 13 |

Station and age are never on a button and never in a prompt. Station falls out of scenes 1, 5, 10 and 13. Age falls
out of accumulated `LostYears` and out of scenes 12 and 13. Ages appear only in stage directions, which the player
does not read. The age a stage direction opens with is the age the 3D render draws the character at: it is carried on
`Scene.Age`, and `SceneCatalogTests` reads the word back out of the direction and fails the run when the two differ,
so a scene cannot be written for a child of ten and drawn at seventeen. The last scene names no year because it
happens at whatever age the life has reached, and it is the only one that may.

### Rules the writing keeps

- No option states a number to the player, names a stat, or names a station. Narrative amounts stay narrative, and
  the exact effect of an option is shown beside it by machinery that derives it from the consequences listed here.
- Prose is second person past tense, plain.
- Every scene has to earn its place. If a scene could be cut and the character would come out the same, it is a bad
  scene, and the fix is to replace it rather than to soften it.
- Nothing is steered. No option is the correct answer to its scene, and no kind of character has only one road to it:
  a mounted fighter can arrive through the fire, through what they could do, through what the yard said, or through
  what they bought, and a reader of hands can arrive through the house they came from, the man who taught them, or
  the work they ended up named for.
- The run keeps the order of a life, because a life told out of order reads as broken rather than as artful. What was
  thrown out is the questionnaire, not the chronology.
- Options within a scene are equal in weight to each other. Scenes differ from each other, and the severity line on
  each scene says how much. Scene 12 varies its `LostYears` on purpose, one answer down to none: how many seasons
  went by is the thing that scene exists to learn, and a winter that took none of them has to cost something else.
- No scene charges the same cost on every one of its answers. A debt, an enemy, a lost year and a shut road only
  ever take, so a scene that puts one of those on all of its answers is not asking about it, it is levying it: the
  player picks how much and never whether. Scene 12 charged `LostYears` six times out of six, which is what made a
  character who wasted nothing impossible to finish young. A trait is exempt and always will be, because its target
  and its sign vary between the answers, so what it does is still the player's to choose.
- The severity line is not a label, it is a claim, so `Scene.Severity` carries it and `SceneCatalogTests` weighs the
  consequences and fails the run when a Defining scene settles no more of a character than a Formative one. Write the
  severity the scene deserves and then give it the consequences that earn the word.
- The title is the scene's own, written here and carried on `Scene.Title`, never a name looked up by the scene's id.
  The ninth scene is two different scenes under one id, and a heading fetched by that id gave a War Sails owner the
  land scene's name over the waterfront. Titles of five words or fewer are Title Case; six or more read as a sentence.
- A trait is spent within what the game can hold. A personality trait runs from minus two to plus two, and the apply
  pipeline clamps to that, so a run that hands out eight steps of valor is promising six of them to nobody. Add up,
  for one trait, the largest movement each scene can give it: that sum is what the run may promise, and it may not
  pass two in either direction. In practice a trait has at most two homes per direction, one step each, and no scene
  moves the same trait the same way on two of its answers. A trait is therefore the scarcest thing an answer can
  carry, which is why it is worth reading and why `LifeProfileScenes` weighs one step against three of anything else.
- An effect line the player has read already says nothing. The panel line is derived from the consequence, so two
  answers carrying the same consequence read identically however differently they are written: the same line may
  stand on at most two answers of one scene and at most an eighth of the answers in the whole catalog, which is what
  stops a player walking thirteen scenes past the same sentence seventeen times.
- The run says whether this character married, and scene 12 is where it says it. Three later chapters ask about the
  house a character came from and the house they have now, and every question none of them answers is answered by
  the life instead: with no scene saying it, the hearth was the one question no life could ever fill, so every spouse
  and every child on this route came from a player overruling their own life. One answer says it, not six, because a
  run where every character is married is as untrue as a run where none is.
- An answer that settles who is in that house carries a `Household` consequence saying so. The household chapters
  used to read those answers back by option id, which no panel could state, so an answer that left a character
  married or an answer that buried both parents did the largest thing in the scene and said nothing about it. The
  declaration is the one copy: the panel prints it and the chapters compose the house out of it.
- A line the life has already contradicted is rewritten rather than withdrawn. An answer whose prose asserts a fact a
  later reading of the life disproves, and a prompt that assumes a house the first scene said there was none of, are
  the same defect: the player is reading a sentence about a character they are not playing. the no-contradiction rule settles what to
  do about it, since taking the answer away is the one thing that is not allowed, so the writing moves instead and the
  answer stays on the table. A variant is read against the answers already given with its own scene held out, because
  the stage records an answer the moment the player lands on it and an answer that read its own scene as settled would
  describe a life the player has not chosen yet.
- A variant states the facts its answer settles in that state, exactly as the plain writing does. A grave is the one
  household fact the prose can quietly omit, so an answer that buries somebody in one state and nobody in another
  says which in the writing for each; that is what `HouseholdDerivationTests` reads, over every variant as well as
  over the plain line.
- No two answers in the run leave the same life behind, and no answer is another answer of its own scene plus
  something. Both are checked rather than read for: the first is a scene that took the player's time and changed
  nothing, and the second is an option there is no state in which to pick.
- The trained weapon is decided in scene 6, which is the scene about what a pair of hands can do. The profile keeps
  the LAST weapon an answer put in them, so a later scene that hands one out quietly overrules it: scene 7 says what
  a yard thought of a man and hands out no weapon but the thing he picked up off a bench, and scene 11 hands out one
  because buying arms is what that answer is. A new weapon anywhere later takes the decision away from scene 6.
- Making is the thinnest thing the run can say about a life: four answers reach it, in scenes 1, 3, 5 and 13, and
  every one of them is behind the character by the time the run is half over. Scenes 6, 9 and 11 each have a place a
  maker's answer belongs in and none of them has one written: the one thing the hands could do, the town's verdict on
  what a man is for, and what the only sum he ever held at once was spent on.
- The stage renders only what the mod can render: the player at any age, the player's parents, siblings, and a mount.
- A stage direction is the moment the scene happens in, and an answer buries somebody either before that moment or
  after it. Scene 1 asks what the house had when the child was small, so the answer that buries the parents buries
  them before the stage's own moment and takes them off it. Scene 2 judges a whole life out of a room the child is
  ten in, so a parent buried by one of its answers is still standing in that room, and taking them out of it would
  be staging a death that answer never put there.

### Consequence vocabulary

Kinds are only those in `Models\ChoiceConsequence.cs`: Debt, Enmity, Goodwill, Ally, Place, Title, LostYears, Item,
Trait, Gate, Household. Traits are only Mercy, Valor, Honor, Generosity, Calculating.

`Goodwill` and `Enmity` targets are held to the four buckets `RelationEffect` already carries: `culture_lords`,
`town_merchants`, `town_gang_leaders`, `village_headmen`. `Item`, `Place`, `Title` and `Ally` targets are written as
plain ids for the code pass to resolve against the game's objects and the mod's own generators; they are descriptions
of the thing wanted, not object ids that exist yet. `Gate` targets are option ids in this file. A place is a yes or a
no and carries no amount, with one exception written as `Place(id, n)`: `the_open_water`, where how much of the life
went out there is the thing the answer is for.

`Household` is the closed set `father_buried`, `mother_buried`, `both_parents_buried`, `both_parents_living`,
`parents_by_then`, `parents_still_standing`, `a_brother`, `a_sister`, `a_sibling`, `a_spouse`, `forebears_buried`, and carries no amount. It says who this answer settles in
the character's own house, which the three household chapters read for every question the player leaves to their
life. A later answer that speaks to the same parent overrules an earlier one, so an answer may say a parent is
living as well as say one is buried, and every one of these is a whole sentence on the panel rather than a noun the
panel frames. One parent is never settled by an answer about the other: `father_buried` says where the father is and
nothing at all about the mother, so a life that buried her earlier does not find her standing again.

`parents_by_then` is the one read off the life rather than carried by the answer. The last scene's `the_old_one` is
about being called old, which stands whatever came before it, so it is never taken off the table and what it settles
moves instead: where the life has already said both parents are living it settles neither, where the life buried one
of them it settles the other, and where the life buried both or never spoke of them it settles both, which is what
the answer always did. The run reads it once, when the answer is given, so the panel states the fact the household
is about to compose.

`parents_still_standing` is the second one read off the life. Scene 11's `you_sent_it_home` sends the coin home to
the people who raised this character, and it used to declare `both_parents_living` flat, which stood a father the
second scene had buried back up on his feet and left that earlier scene quietly untrue. The answer is about where the
money went and stands whatever the life says, so the no-contradiction rule keeps it on the table and moves what it settles: where
nothing has been said about the parents it says both are living, and where the life has already buried one of them or
both it speaks to neither and the coin goes to whoever is left. Its prose is written four times for the four states,
since an answer that sends money to a living mother may not go on describing a living father.

`a_sibling` is the one written where the answer is about a person it deliberately never names. The household
was talking about somebody else under that roof and the writing keeps who they were back, which is the answer; the
character still gets them. The RUN settles whether that is a brother or a sister and whether they came before or
after, once, when the answer is given, so the panel states the person the player is getting rather than hedging
between two. Nothing is rolled at apply time and nothing here names the kind: an answer rewritten to name it would
be a different answer, and would want `a_brother` or `a_sister` instead.

`forebears_buried` is the one the chapters do not read. The three of them ask about parents, siblings and a hearth,
and a generation above the father is above all three, so `FamilyStep` is what reads it and what it builds is the
father's own dead mother and father, married, in the family tree. It is declared here for the same reason the rest
are: an answer that puts two people in the tree and says nothing beside itself is the defect `Household` exists to
close.

### The run War Sails is loaded for

Thirteen scenes either way. The DLC does not add a scene, it replaces one: a second scene 9 is written below, under
the same id, and the catalog puts whichever of the two the installed game calls for. That is not a saving of length,
it is the only way in: a fourteenth scene has to be named in `CharacterCreation\Flow\CreationFlow.cs` to be reached,
and the stage direction, the menu title and the settings row that switches a scene off are all keyed on the scene id,
so a scene standing in another's place under its own id is one the whole flow already knows how to put.

Nothing naval is written anywhere else. A player without the DLC meets the same thirteen scenes, word for word, that
they met before it existed, and `WarSailsGatingTests` reads the catalog that player gets and fails on a naval word in
it. What a War Sails owner gets that a land life does not is `Place(`the_open_water`, n)`, the only target in the
catalog that scores the sea, and through it the three skills the DLC adds.

---

## Scene 1: `cs_scene_what_the_house_had`

**Form:** A. **Targets:** Origins. **Severity:** Formative.

**Title:** Your Family's Means

**Prompt:** When you were small, what did your family have?

**Stage:** The player at seven, in the household's own undyed cloth, standing square and facing front with nothing in
their hands. Both parents behind at a distance, neither of them doing anything, and neither of them on that stage at
all under the answer that buried them before this age. No mount.

### `cs_opt_a_name_people_knew`
**Title:** A Respected Name
**Prose:** There was no money, and there had not been for two generations. Your grandparents were buried, but people in
the valley still respected their name, and later you learned what they had given up to keep it that way.
**Reveals:** Your household's worth was its standing, and you have had the use of that since before you could speak.
**Consequences:** Goodwill(`culture_lords`, 2); Place(`family_seat`); Household(`forebears_buried`)

### `cs_opt_land_and_no_coin`
**Title:** Land but No Money
**Prose:** Your family owned its land and had no money. You ate what you grew and wore what you made.
**Reveals:** You came from property rather than money, and you learned to wait before you learned anything else.
**Consequences:** Place(`home_village`); Goodwill(`village_headmen`, 1)

### `cs_opt_a_bench_and_a_trade`
**Title:** A Workshop and a Trade
**Prose:** The family lived off one workshop and one craft. You could tell good work from bad long before you could do
either.
**Reveals:** Your household lived by a trade, and you were raised inside the standards of it.
**Consequences:** Goodwill(`village_headmen`, 2); Place(`home_workshop`); Goodwill(`town_merchants`, 1)

### `cs_opt_debts_in_other_peoples_books`
**Title:** Debts
**Prose:** Your family owed money to three people, and had since before you were born. Which of them got paid decided
how each year went.
**Reveals:** You were raised inside an obligation you did not make and have not finished.
**Consequences:** Debt(null, 600); Goodwill(`town_merchants`, 2)

### `cs_opt_arms_over_the_door`
**Title:** Weapons Over the Door
**Prose:** There were weapons on the wall, and they were used twice while you were a child. Nobody in your family would
have sold them, even to eat.
**Reveals:** Your household kept steel it would never have sold, and the standing that came with it was yours
before you had a say.
**Consequences:** Goodwill(`town_gang_leaders`, 2); Goodwill(`culture_lords`, 1)

### `cs_opt_a_road_and_no_roof`
**Title:** No Home, Only the Road
**Prose:** Your family had no house, only a cart and a trade route. Your parents were buried beside that road while you
were small, and the rest of the caravan raised you.
**Reveals:** You had no fixed place, the road took both the people who made you, and the country between places is the
thing you actually come from.
**Consequences:** Place(`open_country`); Item(`pack_mule`, 1); Goodwill(`town_merchants`, 1); Household(`both_parents_buried`)

---

## Scene 2: `cs_scene_the_one_always_in_the_wrong`

**Form:** C. **Targets:** Origins, Inclination. **Severity:** Formative. **Carries a gate.**

**Title:** Who Got the Blame

**Prompt:** Who in your family was always blamed when you were a child, and did they deserve it?

**Prompt when `the-life-had-no-house`:** Who among the travelers who raised you was always blamed, and did they deserve it?

**Stage:** The player at ten, indoors in house clothes, sitting on the floor at the edge of a room. Both parents on
stage mid-argument, facing each other rather than the player. A sibling in the doorway, listening.

### `cs_opt_your_brother_and_he_was`
**Title:** My Brother, Who Deserved It
**Prose:** Your brother took what he wanted and the family let him. You kept count when nobody else would.
**Reveals:** You were the one keeping the account in a household that had agreed not to keep one.
**Consequences:** Trait(`Calculating`, 1); Trait(`Generosity`, -1); Household(`a_brother`)

### `cs_opt_your_aunt_and_she_was_not`
**Title:** My Aunt, Who Did Not
**Prose:** Everyone blamed your aunt, and you were the only one who sat with her afterward. She taught you things nobody
else in the family knew.
**Prose when `the-life-had-no-house`:** Everyone blamed the woman you called your aunt, and you were the only one who
sat with her afterward. She taught you things nobody else on that road knew.
**Reveals:** You went to the one everyone else had written off, and you were paid for it in knowledge.
**Consequences:** Ally(`the_one_nobody_sat_with`); Goodwill(`village_headmen`, 1)

### `cs_opt_your_father_and_he_was`
**Title:** My Father, Who Deserved It
**Prose:** Your father made bad decisions and lost most of what his parents left him. He is buried now, and so are they.
**Reveals:** You learned what a run of bad decisions costs by living inside one.
**Consequences:** Debt(null, 400); Place(`family_seat`); Household(`father_buried`); Household(`forebears_buried`)

### `cs_opt_your_mother_and_she_was_not`
**Title:** My Mother, Who Did Not
**Prose:** Your mother made a hard decision nobody else would make, and it was the right one. She was buried years ago,
still blamed for it, and you still defend her.
**Reveals:** You will take the unpopular side of somebody who was correct, and you do it when they cannot hear you.
**Consequences:** Trait(`Honor`, 1); Goodwill(`village_headmen`, 2); Household(`mother_buried`)

### `cs_opt_it_was_you_and_they_were_right`
**Title:** Me, and I Deserved It
**Prose:** It was you, and they were right. Twice you cost the family money it did not have.
**Reveals:** Your own household had given up on you, and their reason for it was a good one.
**Consequences:** Debt(null, 500); Goodwill(`town_gang_leaders`, 1); Trait(`Honor`, -1); Gate(`cs_opt_the_steward_who_took_you_in`); Gate(`cs_opt_you_took_it_upward`)

### `cs_opt_it_was_you_and_they_were_not`
**Title:** Me, and I Did Not
**Prose:** You were blamed for things you had not done, and by nine you had stopped arguing. You learned to stay out of
sight when decisions were being made.
**Reveals:** You carried other people's blame young, and what you learned from it was how not to be found.
**Consequences:** Trait(`Valor`, -1); Place(`home_woodland`)

---

## Scene 3: `cs_scene_the_store_burned`

**Form:** D. **Targets:** Origins (starting means), Inclination. **Severity:** Formative.

**Title:** The Fire

**Prompt:** When fire took your family's storehouse, what one thing did you save and still have?

**Prompt when `the-life-had-no-house`:** When fire took the storehouse your caravan was using, what one thing did you save and still have?

**Stage:** The player at thirteen, soot to the elbows, one sleeve burned through, night clothes, holding the thing
itself. A younger sibling standing well back, watching and not helping. Firelight from off stage.

### `cs_opt_the_sword_off_the_hooks`
**Title:** The Family Sword
**Prose:** You grabbed the sword hanging over the door. It was the oldest thing your family owned, and nobody had ever
suggested selling it.
**Reveals:** What your household counted as its worth was made of steel, and you went back through a burning
door for it without deciding to.
**Consequences:** Item(`family_sword`, 1); Place(`family_seat`)

### `cs_opt_the_box_of_papers`
**Title:** The Money and the Records
**Prose:** You knew where the money was hidden. You saved it along with the papers that showed who owed what, and the
papers were worth more.
**Reveals:** Your household kept written accounts of what it owed and was owed, and you had been paying
attention to them.
**Consequences:** Item(`coin_pouch`, 1); Goodwill(`town_merchants`, 1)

### `cs_opt_the_bench_chest`
**Title:** The Tool Chest
**Prose:** You dragged out the tool chest. Everything else could be bought again, but good tools could not.
**Reveals:** Your household's living came out of its hands, and you already understood that a trade travels.
**Consequences:** Item(`craft_tools`, 1); Place(`home_workshop`)

### `cs_opt_the_halter_and_what_was_on_it`
**Title:** The Horse
**Prose:** You cut the animals loose and led out the one horse that would not leave. You still keep its rope on your
saddle.
**Reveals:** You are steadier with animals in a panic than you are with people in one.
**Consequences:** Item(`riding_horse`, 1); Goodwill(`village_headmen`, 2)

### `cs_opt_the_stores_off_the_back_wall`
**Title:** The Winter Food
**Prose:** You saved the winter food and nothing else, and people laughed at you that night. That food fed four families
until spring.
**Reveals:** You took the thing that would still be feeding people next season over the thing worth most that
night.
**Consequences:** Item(`trade_goods`, 1); Goodwill(`village_headmen`, 1)

### `cs_opt_nothing_your_hands_were_full`
**Title:** My Sister
**Prose:** Your sister had run back inside, and you carried her out instead of anything else. The family lost everything
it owned, and you have never regretted it.
**Reveals:** You counted people first, and it cost your family every object it had.
**Consequences:** Trait(`Mercy`, 1); Goodwill(`village_headmen`, 1); Place(`home_village`); Household(`a_sister`)

---

## Scene 4: `cs_scene_what_they_called_you_then`

**Form:** E. **Targets:** Inclination, Schooling. **Severity:** Formative. **Carries a gate.**

**Title:** What your family said about you

**Prompt:** What did you overhear your family say about you as a child?

**Stage:** The player at fifteen, in outgrown clothes, standing very still just outside a doorway with their back to
it. A parent inside, seen from behind, mid-sentence. No mount.

### `cs_opt_they_said_you_were_your_fathers_son`
**Title:** That I was just like my father
**Prose:** They meant it partly as praise and partly as a warning. People in the valley said the same thing about you
for years.
**Reveals:** You are placed, and everyone who meets you has decided most of it before you have spoken.
**Consequences:** Goodwill(`village_headmen`, 2); Place(`home_village`); Gate(`cs_opt_the_crew_that_asked_no_names`)

### `cs_opt_they_said_you_would_not_stay`
**Title:** That I Would Not Stay
**Prose:** They were not angry. They said you would leave as if it were already decided, and you realized they were
right.
**Reveals:** The people who raised you had stopped counting on you being there, and the road had you before you
had decided on it.
**Consequences:** LostYears(1); Place(`open_country`); Goodwill(`town_merchants`, 1)

### `cs_opt_they_said_you_were_soft`
**Title:** That I Was Too Soft
**Prose:** One defended you and one did not, and the one who did not won the argument. You have been trying to prove
them wrong ever since.
**Reveals:** You were marked gentle young, and a great deal of what you have done since was aimed at that.
**Consequences:** Trait(`Valor`, 1); LostYears(2); Enmity(`village_headmen`, 1)

### `cs_opt_they_said_you_never_forgot_anything`
**Title:** That I Held Grudges
**Prose:** They listed three grudges you still held, and they were right about all three.
**Reveals:** You keep accounts of people, and the ones nearest to you find it hard to live beside.
**Consequences:** Goodwill(`town_merchants`, 2); Enmity(`village_headmen`, 1)

### `cs_opt_they_said_you_should_be_taught`
**Title:** That I should be sent away to learn
**Prose:** They agreed you should be trained, though it cost more than the family had. They found the money anyway, and
you never asked how.
**Reveals:** Your household spent something it could not spare on getting you taught.
**Consequences:** Debt(null, 400); Goodwill(`culture_lords`, 1); Gate(`cs_opt_nobody_taught_you`)

### `cs_opt_they_said_nothing_about_you`
**Title:** Nothing. They were not talking about me
**Prose:** You waited to hear your name, but they were talking about someone else. You went inside and never mentioned
it.
**Reveals:** Nobody had formed a view of you, which left you nothing to trade on and left you useful to the
people who prefer a man nobody can place.
**Consequences:** Trait(`Calculating`, -1); Goodwill(`town_gang_leaders`, 1); LostYears(1); Household(`a_sibling`)

---

## Scene 5: `cs_scene_the_man_who_taught_you`

**Form:** C. **Targets:** Schooling. **Severity:** Defining. **Carries gates.**

**Title:** Who Trained You

**Prompt:** Who trained you when you were young, and were people right about him?

**Stage:** The player at seventeen, in whatever that work put them in, standing with their hands turned out where
they can be seen. No family on stage. A mount saddled at the edge or no mount at all, depending on the choice.

### `cs_opt_the_steward_who_took_you_in`
**Title:** A great household's steward, and people were right that he helped me
**Prose:** A steward picked you out of a crowd in the town square and took you into a great household. People said he
did you the biggest favor of your life, and they were right.
**Reveals:** You were raised inside a great household, and you know how one runs from underneath.
**Consequences:** Goodwill(`culture_lords`, 2); Place(`nearest_castle`); LostYears(1)

### `cs_opt_the_caravan_master`
**Title:** A caravan master, and people were wrong to doubt him
**Prose:** People said he was working you for nothing but food. In fact he showed you four towns and taught you how
prices change between them.
**Reveals:** You were trained on roads by people who move goods, and you still defend the man who did it.
**Consequences:** Goodwill(`town_merchants`, 2); Place(`nearest_town`); Item(`pack_mule`, 1)

### `cs_opt_the_sergeant`
**Title:** A sergeant, and people were right that he was dangerous
**Prose:** People said he would get you killed. He drilled you hard anyway, and most of the recruits he trained with you
are dead. You are not.
**Reveals:** You were made in a drill yard and you know exactly what it cost the people beside you.
**Consequences:** Goodwill(`culture_lords`, 2); Goodwill(`town_gang_leaders`, 1)

### `cs_opt_the_craftsman`
**Title:** A craftsman, and people were wrong that he used me
**Prose:** People said he kept you working too long for too little. He did, but he also made sure your work was good
before he let you call it finished.
**Reveals:** You served the whole of an apprenticeship, and you are not sorry about the years it ate.
**Consequences:** Goodwill(`town_merchants`, 2); Place(`home_workshop`); LostYears(2)

### `cs_opt_the_crew_that_asked_no_names`
**Title:** A stranger with a crew, and people were right to warn me
**Prose:** A man who never gave his name picked you for his crew and never told you what the work was for. Everyone who
warned you about him was right, but none of them offered you anything better.
**Reveals:** You came up inside something unlawful, and you have not settled your account with it.
**Consequences:** Goodwill(`town_gang_leaders`, 2); Debt(null, 400); Gate(`cs_opt_you_took_it_upward`)

### `cs_opt_nobody_taught_you`
**Title:** Nobody. I Taught Myself
**Prose:** Nobody took you on, and people said you would come to nothing. You learned everything yourself, slowly, with
nobody to correct you.
**Reveals:** Nothing about you was given to you, and it took years longer than it needed to.
**Consequences:** Place(`home_woodland`); LostYears(3); Gate(`cs_opt_you_could_ride_at_a_man`)

---

## Scene 6: `cs_scene_what_you_could_do`

**Form:** A. **Targets:** Mastery. **Severity:** Formative.

**Title:** Your Best Skill

**Prompt:** By the time you were grown, what could you do better than anyone around you?

**Stage:** The player at twenty-two, working clothes, sleeves shoved back past the elbow, doing the thing with their
hands. No family. A mount standing loose behind on a dropped rein.

### `cs_opt_you_could_shoot`
**Title:** Shoot
**Prose:** You hit what you aimed at, and you could never explain how. It got you work in places that had nothing else
to offer.
**Reveals:** You settle a problem from a distance, and the villages with nothing else to offer keep a place for
you.
**Consequences:** Item(`hunting_bow`, 1); Goodwill(`village_headmen`, 2)

### `cs_opt_you_could_hold_a_doorway`
**Title:** Hold a Line
**Prose:** You could hold a narrow spot long after it made sense to retreat, and other fighters would hold it with you.
**Reveals:** You would rather hold a line than break one, and other people steady up when you are on it.
**Consequences:** Item(`spear`, 1); Goodwill(`village_headmen`, 1)

### `cs_opt_you_could_ride_at_a_man`
**Title:** Charge on Horseback
**Prose:** You could ride straight at an enemy without flinching. People talked about it, and it is the one thing you
are vain about.
**Reveals:** You fight from a horse or you do not fight, and there was a horse in your life early enough to matter.
**Consequences:** Item(`lance`, 1); Goodwill(`culture_lords`, 2)

### `cs_opt_you_could_price_a_load`
**Title:** Judge the Value of Goods
**Prose:** You could look at a cart and know what its load would sell for two towns away. Merchants started asking you
to look at theirs.
**Reveals:** You read goods and margins the way other people read weather, and it is known where goods change hands.
**Consequences:** Goodwill(`town_merchants`, 2); Place(`nearest_town`)

### `cs_opt_you_could_get_into_a_shut_room`
**Title:** Get Into Locked Places
**Prose:** You learned locks, walls and when the guard changes, and then you learned what people would pay for that. You
have never been short of work.
**Reveals:** A closed thing is an invitation to you, and the people who need that done know your name.
**Consequences:** Goodwill(`town_gang_leaders`, 2); Place(`nearest_hideout`)

### `cs_opt_you_could_keep_a_hurt_man_alive`
**Title:** Treat the Wounded
**Prose:** People sent for you when someone was badly hurt. You stayed calm, and many of the people you treated are
still alive.
**Reveals:** You are the one who is steady over a wound, which is rarer in a crowd than anybody expects.
**Consequences:** Goodwill(`village_headmen`, 2); Trait(`Mercy`, 1)

---

## Scene 7: `cs_scene_what_the_yard_said`

**Form:** E. **Targets:** Mastery. **Severity:** Defining. **Carries a gate.**

**Title:** Your First Real Fight

**Prompt:** After your first real fight, what did the people who fought beside you say about you?

**Stage:** The player at twenty-three, half dressed, barefoot on stone, one hand flat on a wall, listening. Nobody
else on stage.

### `cs_opt_he_does_not_stop`
**Title:** That I Did Not Stop
**Prose:** They said you kept pushing forward after everyone else had stopped. You had not noticed you were doing it.
**Reveals:** Your instinct is to close, and it is the people who trade in that kind of nerve who remembered it.
**Consequences:** Trait(`Valor`, 1); Trait(`Mercy`, -1); Goodwill(`town_gang_leaders`, 2)

### `cs_opt_he_held_the_passage`
**Title:** That Nobody Got Past Me
**Prose:** They talked about how long you held the doorway and who was behind you. Nobody has said anything better about
you since.
**Reveals:** You stood where nothing could pass, and the people who were behind you say so where it counts.
**Consequences:** Goodwill(`culture_lords`, 2); Goodwill(`town_gang_leaders`, 2)

### `cs_opt_he_was_up_where_it_was_safe`
**Title:** That I Stayed Somewhere Safe
**Prose:** They were right about where you were, up high, and wrong about how little you did from there. You never
corrected them.
**Reveals:** You went up and found the view, and the yard settled on a version of you that you have never
bothered to correct.
**Consequences:** Trait(`Calculating`, 1); Enmity(`culture_lords`, 1); Place(`nearest_castle`)

### `cs_opt_he_came_round_the_outside_mounted`
**Title:** That My Charge Ended It
**Prose:** They said your charge around the flank ended the fight, which was true. The story spread and did you good.
**Reveals:** You went for the animal before you went for anything to hold, and it was seen by the right people.
**Consequences:** Goodwill(`culture_lords`, 1); Place(`open_country`); Goodwill(`town_merchants`, 2)

### `cs_opt_he_fought_with_what_was_on_the_bench`
**Title:** That I fought with a tool
**Prose:** They laughed that you fought with the heaviest tool you could grab, until two of them admitted what it had
done.
**Reveals:** You bring weight to a fight rather than skill, and it has never yet been the wrong answer.
**Consequences:** Item(`two_handed_axe`, 1); Goodwill(`town_gang_leaders`, 1)

### `cs_opt_he_was_not_in_the_yard`
**Title:** Nothing. I was carrying the wounded
**Prose:** You spent the fight carrying wounded people to safety, and fighters do not count that. Some of those people
are alive because of you.
**Reveals:** You were not in the fight, and the people who keep score know it and always will.
**Consequences:** Ally(`the_one_you_carried`); Trait(`Valor`, -1); Gate(`cs_opt_took_it_and_kept_it`)

---

## Scene 8: `cs_scene_the_verdict`

**Form:** C. **Targets:** Hinge. **Severity:** Defining. **Carries gates.**

**Title:** The Execution

**Prompt:** When someone you knew was wrongly executed and a powerful man stayed silent, who did you blame, and what did you do?

**Stage:** The player at twenty-six, travel-worn clothes, standing very still with empty hands, facing off stage.
Nobody else on stage.

### `cs_opt_you_took_it_upward`
**Title:** The judge, so I complained to his superiors
**Prose:** You took the case to the judge's superiors, and then to theirs. It took most of a year and most of your
money, and it helped a little, too late to matter.
**Reveals:** You believe the structure can be made to answer, and you spent a year proving it half true.
**Consequences:** Trait(`Honor`, 1); Goodwill(`culture_lords`, 1); Debt(null, 400); LostYears(1)

### `cs_opt_the_silent_one_was_the_worst_of_them`
**Title:** The man who stayed silent, so I shamed him publicly
**Prose:** You said in front of the people he depended on that his silence was worse than the sentence. You have not
spoken to him since.
**Reveals:** You judge the ones who stood by harder than the one who acted, and you say so out loud.
**Consequences:** Enmity(`culture_lords`, 1); Goodwill(`village_headmen`, 2)

### `cs_opt_the_crowd_was_in_the_wrong`
**Title:** Everyone Who Watched, Myself Included
**Prose:** You blame everyone who watched and did nothing, yourself included. You remember who was there.
**Reveals:** You went quiet instead of loud, and nothing about that afternoon is finished.
**Consequences:** Enmity(`town_merchants`, 1); Goodwill(`town_gang_leaders`, 1); Place(`nearest_town`)

### `cs_opt_he_had_earned_something_and_not_this`
**Title:** Partly the Dead Man Himself
**Prose:** He was innocent of that crime but guilty of others, and you say both. You still borrowed money to support his
family for two winters.
**Reveals:** You can hold a man guilty and still take on what he was carrying, and you did not count the cost first.
**Consequences:** Goodwill(`village_headmen`, 1); Debt(null, 800); Trait(`Generosity`, 1)

### `cs_opt_you_were_in_the_wrong_for_standing_there`
**Title:** Myself, so I took his body down
**Prose:** You pushed through the crowd and took his body down, hours too late. You were not welcome anywhere for a long
time afterward.
**Reveals:** You answer an injustice with your hands in front of witnesses, and a great house has your name written.
**Consequences:** Enmity(`culture_lords`, 2); Place(`nearest_hideout`); Gate(`cs_opt_took_it_and_kept_it`); Gate(`cs_opt_the_name_of_a_house`)

### `cs_opt_nobody_was_that_is_how_it_works`
**Title:** Nobody, So I Left Town
**Prose:** You decided that is simply how the world works. You left within the hour and have not stayed anywhere long
since.
**Reveals:** You stopped believing a place would hold, and you have been paying for that in years.
**Consequences:** LostYears(3); Place(`open_country`)

---

## Scene 9: `cs_scene_what_the_town_said`

**Form:** E. **Targets:** Hinge, Intent. **Severity:** Defining.

**Title:** Your Reputation in Town

**Prompt:** When a stranger asked about you during your years looking for work in town, what did the other workers say?

**Stage:** The player at twenty-nine, in working clothes gone the shape of the work, hood up, standing still in a
crowd with their back to the speakers. No mount.

### `cs_opt_they_said_you_were_the_one_they_sent`
**Title:** That I Got Things Done
**Prose:** They listed the jobs you had handled for the town, and the stranger stopped them before they finished.
**Reveals:** The place you lived in used you for the road rather than for the bench, and it never asked you for
anything else.
**Consequences:** Goodwill(`town_merchants`, 2); Place(`nearest_castle`)

### `cs_opt_they_said_you_were_already_spoken_for`
**Title:** That I already had a patron
**Prose:** They told him someone powerful was already keeping you. It was not true, but you had carried yourself as if
it were.
**Reveals:** You read as retained, and doors have been opening ahead of you for a reason you never arranged.
**Consequences:** Goodwill(`culture_lords`, 2); Place(`nearest_castle`)

### `cs_opt_they_said_you_were_not_to_be_pushed`
**Title:** That I Was Dangerous
**Prose:** They warned him about you and told a story that never happened. You have let it spread because it keeps
people from bothering you.
**Reveals:** The town kept its distance from you on purpose, and the people who trade in distance had found you
before you noticed them.
**Consequences:** Goodwill(`town_gang_leaders`, 1); Trait(`Mercy`, -1); Enmity(`town_merchants`, 1)

### `cs_opt_they_said_you_were_owed`
**Title:** That Someone Owed Me
**Prose:** One person spoke up about what you had done for them one winter. They found you that evening and have stayed
with you since.
**Reveals:** Somebody there had been keeping your account while you were not keeping it, and they left with you.
**Consequences:** Ally(`the_one_who_spoke_for_you`); Goodwill(`town_merchants`, 1)

### `cs_opt_they_said_you_came_cheap`
**Title:** That I Came Cheap
**Prose:** They named a price for your work, lower than you thought you were worth. The stranger paid it without
arguing, which hurt more.
**Reveals:** You heard what you had let a place have you for, and you have not felt you owed that town a day since.
**Consequences:** Item(`coin_pouch`, 1); Trait(`Honor`, -1); Place(`nearest_town`)

### `cs_opt_they_said_it_had_come_in_with_you`
**Title:** That I Brought Trouble
**Prose:** They said the town was quieter before you came, and blamed you for trouble other people caused. You left with
the crowd and said nothing.
**Reveals:** The place you settled in counts you as the thing it has to get through, and you keep somewhere else
ready now.
**Consequences:** Enmity(`town_merchants`, 2); Place(`nearest_hideout`); Goodwill(`town_gang_leaders`, 2)

---

## Scene 9 (War Sails): `cs_scene_what_the_town_said`

**Form:** E. **Targets:** Hinge, Intent. **Severity:** Defining. **Stands in scene 9's place when the naval DLC is
loaded, under the same id.**

**Title:** Your Reputation at the Port

The run is thirteen scenes either way. War Sails does not make it longer, it makes the ninth situation a different
one: the same question, the same weight and the same slot, asked on a waterfront instead of in a square. A player
without the DLC never meets a word of this and the scene above is their ninth; a player with it never meets the scene
above. Nothing else in the run changes, which is checked rather than claimed.

Two of the six answers put years on the water, and `Place(`the_open_water`, n)` is the only target in the catalog
that scores the sea. The amount on it is how much of the life went out there, which is the one exception to places
being a yes or a no: the difference between a man who was out every season and a man who went out when nothing else
was hiring is the whole of what those two answers are worth, and the three skills the DLC adds are drawn from it.
The other four answers say the life stayed ashore, and a life that stayed ashore comes out of the run exactly as it
does without the DLC installed.

**Prompt:** When a ship's master asked about you during your years looking for work at the port, what did the other sailors say?

**Stage:** The player at twenty-nine, in working clothes gone the shape of the work, hood up, standing still in a
crowd with their back to the speakers. No mount.

### `cs_opt_they_said_you_were_worth_keeping`
**Title:** That I Was Worth Hiring
**Prose:** They listed your voyages and what you brought back from each, and the master had heard enough halfway
through. You had never turned back from a crossing.
**Reveals:** The water is where your working life went, and the ground you came off has closed behind you.
**Consequences:** Place(`the_open_water`, 5); Trait(`Mercy`, -1); Enmity(`village_headmen`, 1)

### `cs_opt_they_said_you_went_out_anyway`
**Title:** That I sailed when nobody else would
**Prose:** They named two risky voyages that year and what was aboard. You never asked what the cargo was, and you were
paid well not to.
**Reveals:** You have been out there, and the work that took you out is the work nobody writes down.
**Consequences:** Place(`the_open_water`, 3); Goodwill(`town_gang_leaders`, 2)

### `cs_opt_they_said_you_had_come_ashore`
**Title:** That I had quit the sea
**Prose:** They said you stopped sailing years ago and gave the wrong reason. You let it stand, because what you came
ashore with matters more to you.
**Reveals:** You took the money and stayed on the land, and you have let a story you know to be false pay for it.
**Consequences:** Item(`coin_pouch`, 2); Trait(`Honor`, -1); Goodwill(`town_merchants`, 1)

### `cs_opt_they_said_you_priced_everything`
**Title:** That I could price any cargo
**Prose:** They said you could walk a deck and know what the cargo was worth without looking under the covers. Nobody
argued.
**Reveals:** What the front decided you were for was the ledger rather than the crossing, and it is not only
merchants who send for a man who cannot be bought a number from.
**Consequences:** Goodwill(`town_merchants`, 2); Item(`trade_goods`, 1); Goodwill(`culture_lords`, 1)

### `cs_opt_they_said_somebody_there_owed_you`
**Title:** That Someone There Owed Me
**Prose:** One sailor spoke up about a night you helped him three winters ago. He found you that evening and has stayed
with you since, and the men who run the port remember he spoke for you.
**Reveals:** One man there kept your account when nobody else was keeping it, and he left with you and paid for
saying so.
**Consequences:** Ally(`the_one_who_spoke_for_you`); Enmity(`town_gang_leaders`, 1)

### `cs_opt_they_said_the_front_had_changed`
**Title:** That I Brought Trouble
**Prose:** They said the port was quieter before you came, and blamed you for trouble other sailors caused. You stayed
in line and went aboard with everyone else.
**Reveals:** The place you worked out of counts you as the thing it has to get through, and you keep somewhere else
ready now.
**Consequences:** Enmity(`town_merchants`, 2); Place(`nearest_hideout`); Goodwill(`town_gang_leaders`, 1)

---

## Scene 10: `cs_scene_the_seat`

**Form:** C. **Targets:** Intent. **Severity:** Defining.

**Title:** The Offer

**Prompt:** When a powerful man offered you something valuable for your loyalty, what did you think of him, and what did you do?

**Stage:** The player at thirty-two, in the best they own, seated, both hands flat on the table. Nobody else on
stage.

### `cs_opt_took_it_and_kept_it`
**Title:** He was honest, so I swore to him and kept my word
**Prose:** You accepted, swore loyalty, and have never broken your oath. It closed off every other path, and you have
not regretted it.
**Reveals:** You are bound to somebody above you, publicly, and that binding is the largest fact about you.
**Consequences:** Title(`sworn_of_the_house`); Place(`granted_holding`)

### `cs_opt_he_was_buying_cheap`
**Title:** He was using me, so I took it and betrayed him
**Prose:** You accepted, took what he gave, and then did what you wanted anyway. He found out, and now he tells the
story his way.
**Reveals:** You hold what you were given and owe nothing for it, and everyone who matters knows how you got it.
**Consequences:** Title(`oathbreaker`); Enmity(`culture_lords`, 2); Item(`coin_pouch`, 2); Gate(`cs_opt_the_name_of_a_house`)

### `cs_opt_he_was_honest_and_you_said_the_part_he_had_not`
**Title:** He was honest, so I refused him openly
**Prose:** You said out loud what he wanted in return, thanked him, and refused. He still tells that story, and not
against you.
**Reveals:** You will give up a real thing rather than hold it on terms nobody will say aloud.
**Consequences:** Goodwill(`culture_lords`, 1); Trait(`Calculating`, -1); Goodwill(`town_merchants`, 1)

### `cs_opt_he_was_smaller_than_he_thought`
**Title:** He Offered Too Little
**Prose:** You told him what you really wanted, which was far more than he had offered. He laughed, then stopped
laughing and asked you to repeat it.
**Reveals:** You would not be placed, and you told a powerful man so to his face and let it stand.
**Consequences:** Title(`the_one_who_asked`); Enmity(`culture_lords`, 1)

### `cs_opt_he_was_a_fool_and_you_took_the_portable_part`
**Title:** He was a fool, so I took something smaller
**Prose:** You turned down his offer and asked for something you could take with you instead. He agreed, a little
insulted, and you left the region before the season changed.
**Reveals:** You will trade a great deal of standing for the freedom to be somewhere else next year.
**Consequences:** Item(`coin_pouch`, 2)

### `cs_opt_he_was_nothing_to_you`
**Title:** He meant nothing. I ignored him
**Prose:** You finished your drink and walked out without answering. He never asked again, and you never went back to
that town.
**Reveals:** You will not be held to an answer, and you cost yourself a place rather than give one.
**Consequences:** LostYears(1); Place(`open_country`)

---

## Scene 11: `cs_scene_the_purse`

**Form:** D. **Targets:** Intent (starting means). **Severity:** Defining.

**Title:** Your First Fortune

**Prompt:** What did you buy with the most money you ever held that you still have today?

**Stage:** The player at thirty-four, standing beside a saddled mount, the thing itself in hand or on the animal.
Nobody else on stage.

### `cs_opt_a_horse_and_a_harness`
**Title:** A Horse
**Prose:** You spent it all on one good horse and its gear. Everyone said it was far too much for a horse. They were
right, and you would do it again.
**Reveals:** You intend to be somewhere quickly and to arrive above everyone already standing there.
**Consequences:** Item(`war_horse`, 1); Item(`riding_tack`, 1)

### `cs_opt_arms_and_mail`
**Title:** Weapons and Armor
**Prose:** You bought good weapons and armor instead of a lot of cheap gear. You have never needed to replace any of it.
**Reveals:** You expect to be fighting, and you expect to survive being wrong about something.
**Consequences:** Item(`mail_hauberk`, 1); Item(`one_handed_sword`, 1)

### `cs_opt_a_wagon_and_a_load`
**Title:** Trade Goods
**Prose:** You spent it all on goods and pack animals, which left you broke that night. By the end of the season you had
made it back.
**Reveals:** You put money to work rather than into your hands, and you are known where goods change hands.
**Consequences:** Item(`pack_mule`, 2); Item(`trade_goods`, 1); Goodwill(`town_merchants`, 2)

### `cs_opt_men_who_would_come`
**Title:** Men to Follow Me
**Prose:** You paid men a full season in advance, and they followed you. You still owe someone for that season, and they
have not forgotten.
**Reveals:** You spent it on other people rather than on equipment, and you went into debt to do it.
**Consequences:** Ally(`the_paid_men`); Debt(null, 600); Goodwill(`town_gang_leaders`, 1)

### `cs_opt_a_writ_and_a_name`
**Title:** Official Papers
**Prose:** You spent it on an official document and the signatures that make it count. It opens doors that weapons
cannot.
**Reveals:** You went for standing rather than goods, and you know exactly what standing costs.
**Consequences:** Title(`holder_of_the_writ`); Goodwill(`culture_lords`, 2)

### `cs_opt_you_sent_it_home`
**Title:** Nothing. I Sent It Home
**Prose:** You kept enough to eat and sent the rest to your parents, both still alive in the house you grew up in. They
have never spent it.
**Prose when `the-life-buried-the-father`:** You kept enough to eat and sent the rest to your mother, who has lived
alone since your father was buried. She has never spent it.
**Prose when `the-life-buried-the-mother`:** You kept enough to eat and sent the rest to your father, who has lived
alone since your mother was buried. He has never spent it.
**Prose when `the-life-buried-them-both`:** You kept enough to eat and sent the rest to the people who raised you after
your parents were buried. They have never spent it.
**Reveals:** You are riding out with nothing on purpose, and there is a household behind you that owes you.
**Consequences:** Goodwill(`village_headmen`, 1); Trait(`Generosity`, 1); Place(`home_village`); Household(`parents_still_standing`)

---

## Scene 12: `cs_scene_the_winter_between`

**Form:** A. **Targets:** Seasoning. **Severity:** Habit.

**Title:** Your Free Seasons

**Prompt:** What did you do in the seasons when you had no work, no war and nowhere to be?

**Stage:** The player at thirty-six, indoor clothes, seated by a fire, hands occupied or empty depending on the
choice. Nobody else on stage.

### `cs_opt_one_thing_until_it_was_right`
**Title:** Practiced My Best Skill
**Prose:** You practiced your best skill every day until you were better at it than the person who taught you.
Everything else got worse.
**Reveals:** You are narrow and you chose to be, it took more seasons than anything else on this page, and
nobody around you got a share of them.
**Consequences:** LostYears(2); Honed(2); Trait(`Generosity`, -1); Goodwill(`town_merchants`, 1)

### `cs_opt_whatever_work_came`
**Title:** Took Any Work Offered
**Prose:** You took every job that came along, none of them related. You can start most jobs well and finish none of
them perfectly.
**Reveals:** You spread yourself across everything available, it shows in both directions, and half a valley
has had a day of your work.
**Consequences:** LostYears(1); Goodwill(`village_headmen`, 1)

### `cs_opt_you_taught_it`
**Title:** Taught Someone Younger
**Prose:** You taught someone younger what you knew and found out how much you had never put into words. They are still
with you.
**Reveals:** You had enough to give away, and you gained a person by giving it.
**Consequences:** Ally(`the_apprentice`); LostYears(1)

### `cs_opt_you_married_that_winter`
**Title:** Got Married
**Prose:** You married during one of those seasons, in an arrangement between two families. Your spouse is still waiting
to hear from you.
**Reveals:** Those seasons left a person in your house rather than years behind you, and the people of the place that
person came from count you as one of their own.
**Consequences:** Goodwill(`village_headmen`, 2); Debt(null, 400); Household(`a_spouse`)

### `cs_opt_you_drank_them`
**Title:** Wasted Them
**Prose:** You wasted several of them and ended up owing money to people you would rather not owe.
**Reveals:** Years came out of your life and left nothing behind them but the account, and the people holding
it are patient for a living.
**Consequences:** LostYears(3); Debt(null, 500); Goodwill(`town_gang_leaders`, 1)

### `cs_opt_you_walked`
**Title:** Traveled
**Prose:** You traveled with no destination and came back when the weather turned. You know the land between four towns
better than the couriers do.
**Reveals:** You gave the time to country rather than to craft, and it is in your legs and your eyes.
**Consequences:** LostYears(2); Place(`open_country`)

### `cs_opt_you_wintered_at_another_mans_fire`
**Title:** Stayed with a Lord
**Prose:** A lord's hall took you in every winter. Nobody ever said what you owed in return, and the invitation still
stands.
**Reveals:** Those seasons took nothing out of your life, because a house with room in it carried them for you, and
that account has never been settled or spoken about.
**Consequences:** Goodwill(`culture_lords`, 1); Debt(null, 400)

### `cs_opt_you_healed`
**Title:** Recovered From an Illness
**Prose:** An illness took most of a year, and for a while it looked like you would not recover. You did, slowly.
**Reveals:** A long stretch went by that was never yours to spend, and you came out of it patient.
**Consequences:** LostYears(3); Place(`home_village`)

---

## Scene 13: `cs_scene_the_name_they_use`

**Form:** E. **Targets:** Seasoning. **Severity:** Defining. Final scene.

**Title:** What People Call You

**Prompt:** Today, when strangers talk about you, what do they call you?

**Stage:** The player at whatever age the life has reached, in the clothes the life has given them, standing in a
doorway with their back to the light, listening. Nobody else on stage.

### `cs_opt_the_name_of_a_trade`
**Title:** By My Work
**Prose:** They call you by the work you do, not your family's name. Nobody knows where you were born.
**Reveals:** You are known for one skill and for nothing else, and that took a long time to arrange.
**Consequences:** Title(`by_the_trade`); Goodwill(`town_merchants`, 2); LostYears(1)

### `cs_opt_the_name_of_a_house`
**Title:** By a Great Family's Name
**Prose:** They say the name of a great family and then yours, and nobody finds that strange.
**Reveals:** Your name travels attached to somebody else's, which is worth more than it costs you.
**Consequences:** Title(`of_the_house`); Goodwill(`culture_lords`, 2)

### `cs_opt_the_name_with_a_price_on_it`
**Title:** By the price on my head
**Prose:** There is a bounty on you, and it has gone up. Two of them wanted to go after you, and the third talked them
out of it.
**Reveals:** You are wanted, and the people who deal in wanted men consider you worth knowing.
**Consequences:** Title(`wanted`); Enmity(`culture_lords`, 2); Goodwill(`town_gang_leaders`, 2)

### `cs_opt_the_old_one`
**Title:** Old
**Prose:** They meant it kindly, and they were right. Both your parents were already buried, and you still had not
thought of yourself as old.
**Prose when `the-life-says-both-parents-living`:** They meant it kindly, and they were right. Both your parents were
still alive, and you had gone gray before them.
**Reveals:** More of your life is behind you than in front of it, and other people have started to notice.
**Consequences:** Title(`the_old`); Goodwill(`village_headmen`, 2); LostYears(4); Household(`parents_by_then`)

### `cs_opt_the_name_of_a_place`
**Title:** By Where I Am From
**Prose:** They call you by the valley you come from, though none of them has ever been there.
**Reveals:** Somewhere small is carrying your reputation for you, and you will be measured against it.
**Consequences:** Title(`of_the_place`); Place(`home_village`); Goodwill(`village_headmen`, 1)

### `cs_opt_no_name_at_all`
**Title:** Nothing Yet
**Prose:** They described your coat and the road you came in on, then gave up. Nobody has a name for you yet.
**Reveals:** Nothing has stuck to you but the animal you arrived on, because there has not been time for
anything else to.
**Consequences:** LostYears(2); Goodwill(`town_gang_leaders`, 1); Place(`open_country`)

---

## Gate index

Eight options set a gate, closing seven named options through ten edges. Three of those seven are shut from more
than one place, and that is deliberate: a gate is the only kind of consequence whose repetition the reader counts as
schooling, so a road shut twice reads as a commitment made twice. A gate also carries a little of the hinge, which
is why the run does not simply add more of them: an answer shut from everywhere reads as a life that broke rather
than a life that was taught.

| Gate set in | Option | Closes | In scene |
|---|---|---|---|
| Scene 2 | `cs_opt_it_was_you_and_they_were_right` | `cs_opt_the_steward_who_took_you_in` | 5 |
| Scene 2 | `cs_opt_it_was_you_and_they_were_right` | `cs_opt_you_took_it_upward` | 8 |
| Scene 4 | `cs_opt_they_said_you_were_your_fathers_son` | `cs_opt_the_crew_that_asked_no_names` | 5 |
| Scene 4 | `cs_opt_they_said_you_should_be_taught` | `cs_opt_nobody_taught_you` | 5 |
| Scene 5 | `cs_opt_the_crew_that_asked_no_names` | `cs_opt_you_took_it_upward` | 8 |
| Scene 5 | `cs_opt_nobody_taught_you` | `cs_opt_you_could_ride_at_a_man` | 6 |
| Scene 7 | `cs_opt_he_was_not_in_the_yard` | `cs_opt_took_it_and_kept_it` | 10 |
| Scene 8 | `cs_opt_you_were_in_the_wrong_for_standing_there` | `cs_opt_took_it_and_kept_it` | 10 |
| Scene 8 | `cs_opt_you_were_in_the_wrong_for_standing_there` | `cs_opt_the_name_of_a_house` | 13 |
| Scene 10 | `cs_opt_he_was_buying_cheap` | `cs_opt_the_name_of_a_house` | 13 |

`cs_opt_took_it_and_kept_it`, `cs_opt_you_took_it_upward` and `cs_opt_the_name_of_a_house` can each be closed by
either of two earlier choices, so the gating code must treat a gate as a set membership test rather than a single
flag. Scene 5 is both a gate setter and a gate receiver, and `cs_opt_nobody_taught_you` is both at once, which the
code pass must handle in one direction only: a gate always closes an option in a later scene, never an earlier one.

The sentence printed beside a shut option is written against the edge that shut it, not against the option, because
the code hands back the note of a gate this life actually set and nobody reads the reason behind an answer they did
not give. So `cs_opt_took_it_and_kept_it` gives the man who was not in the yard one reason and the man who took a
body down off a gallows another; where a reason holds whatever shut the door, as with `cs_opt_you_took_it_upward`
and `cs_opt_the_name_of_a_house`, the same sentence goes on every edge and names no cause at all. One reason reads
the life rather than the edge: `cs_opt_you_could_ride_at_a_man` is shut for want of a teacher, and a character an
earlier scene already handed an animal is told the animal was never the part he was missing, since telling him he
never had one contradicts a panel he read scenes ago.
