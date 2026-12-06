public class DialogueChoice
{
    public string playerResponse;
    public string npcResponse;
    public bool allowsReward;

    public DialogueChoice(string playerResponse, string npcResponse, bool allowsReward)
    {
        this.playerResponse = playerResponse;
        this.npcResponse = npcResponse;
        this.allowsReward = allowsReward;
    }
}

public static class NPCLore
{
    public static string GetTutorialIntroduction()
    {
        return "Hello Plenguin! I have an important task for you. Across our nation of Penguinland, something terrible is happening. New machines filled with metal are appearing, and some of our friends are turning red and becoming corrupted. The threat is getting larger and larger and there's a chance it might someday reach our special little village here. As the adventure penguin of the tribe, I need you to go across the land and collect all of the puzzle pieces that you find. When you finish, and bring them back here, I will be able to link them together to create a forcefield of protection over our village. This task is very important, so take some time to walk around the village and get used to moving and interacting with the world before you go. You can use the blue ice teleporter in each region to get around, but they will only work if you have collected all of the puzzle pieces of the region because they're for emergencies only. You can start by collecting the puzzle pieces of the village here, checking out the enemies that we have in containment at the far end of the village, and then start your journey. There will be other friendly penguins that you meet along the way, showing them kindness in these scary times will always benefit you. Good luck, our fate is in your hands. Come back to me if you have questions.";
    }

    public static DialogueChoice[] GetTutorialChoices()
    {
        return new DialogueChoice[]
        {
            new DialogueChoice(
                "How do I move and jump?",
                "Use W, A, S and D to move around, and use your mouse to look around. Press Space to jump. Practice your jumps here in the safety of our village!",
                false),

            new DialogueChoice(
                "How do I interact with things?",
                "Walk close to an object or friendly penguin and press E when the prompt appears.",
                false),

            new DialogueChoice(
                "How do I use my inventory?",
                "Use the number keys to select an inventory slot. Press Q to use the selected item. Press E near an item to pick it up.",
                false),

            new DialogueChoice(
                "What do the potions do?",
                "Jump boost potions allow you to jump higher, health potions restore health, and invisibility potions help you sneak past enemies. Use them wisely!",
                false),

            new DialogueChoice(
                "How do I deal with enemies?",
                "Corrupted penguins will chase you if they notice you, and metal machines can shoot at you. You can fight back or try to avoid them. Practice carefully with the enemies in containment.",
                false),

            new DialogueChoice(
                "What happens if I get hurt?",
                "Keep an eye on your hearts. If you get hurt, you may be sent back to your last checkpoint. If you lose all your hearts, you will have to start your attempt again.",
                false),

            new DialogueChoice(
                "How do I use the teleporters?",
                "Collect all the puzzle pieces in your current region to unlock its blue ice teleporter. Keep an eye on your puzzle piece counter!",
                false),

            new DialogueChoice(
                "Why should I talk to other penguins?",
                "Listen to their stories and show them kindness. Some may give you useful information, coins, or potions.",
                false)
        };
    }

    public static string GetDialogue(int number)
    {
        switch (number)
        {
            case 1:
                return "Hi friend. It's a lovely day isn't it? I was just waddling around in front of my house here when I noticed something strange on the other side of the water. Things have been off recently... Some of my friends have been looking and acting differently. Can you check it out for me?";

            case 2:
                return "AHH! Oh, it's you. I'm sorry to be rude, but you scared me a bit. The other day I went to Frenguin's house to have some fish with him, and something started shooting at me. Ever since then, I've been on edge. If you notice something strange, be careful, okay?";

            case 3:
                return "Hey, dude. Have you noticed that some of our friends look more red than usual? And they're walking in a sort of mechanical way. I'm scared to approach some of them, because Grenguin told me that something happened to him when he interacted with one the other day. If you see a friend that looks more red than usual then try to avoid them.";

            case 4:
                return "Oh god, everything feels all wrong recently. I've been noticing these strange metal machines appearing all over the place. I saw Kenguin assemble one the other night, when I was out for a little moonlight swim. It's just, he seemed different than usual. Something is going on.";

            case 5:
                return "I can't talk now, I've lost something important. I was on my way home from the fish market when this strange metal device starting shooting at me. I lost my precious pebble, and I need to find it before I go home tonight. Let's talk another time.";

            case 6:
                return "Hi there! The weather has been nice and warm recently hasn't it? Although it's a bit strange, I don't think that it should be this warm. I mean, it never has been before. Do you think it's related to those horrible metal machines that I've seen all over the place?";

            case 7:
                return "Oh, my dear friend. How lovely to see you. I wish I could talk more but I am in a bit of a hurry. I promised that I would get back home soon, but I can't seem to find a good path. My normal glacial route has melted, and you know the water is dangerous nowadays. I just need to practice my jumps, I guess. Talk soon!";

            case 8:
                return "Oh dear, oh goodness. I don't know what to do! Have you noticed how hot it has been recently? Ever since those metal things started appearing, the ice is melting and I've even seen fire appear! The world seems quite dangerous these days.";

            case 9:
                return "Watch out for what is behind this wall!";

            default:
                return GetDialogue(1);
        }
    }

    public static string GetElderDialogue(int storyStage, bool hasEnoughTutorialPieces)
    {
        switch (storyStage)
        {
            case 0:
                if (hasEnoughTutorialPieces)
                {
                    return "Incredible! You've gathered all the village puzzle pieces! I am channeling their energy to open the blue ice portal to the Original Labyrinth. Step through it, recover the puzzle pieces there, and return to me!";
                }
                return "Welcome back, Plenguin! Gather all of the puzzle pieces scattered around our village and bring them back to me so I can open the first portal.";

            case 1:
                return "The portal to the Original Labyrinth is open! Step through it and recover the missing puzzle pieces. There's no time to waste—the forcefield must be built!";

            case 2:
                return "You recovered the pieces from the Original Labyrinth! I have infused their energy into your flippers: you have unlocked the DASH ability! Press LEFT SHIFT while moving to dash across wide gaps. I have also opened the portal to the Glacial Frontier. Go recover the pieces within!";

            case 3:
                return "Remember: press LEFT SHIFT while moving to DASH! Step into the portal to the Glacial Frontier whenever you are ready.";

            case 4:
                return "Impressive work braving the Glacial Frontier! The energy has strengthened your resolve. I have granted you +1 MAX HEART! The portal to the Frost Grotto is now open. Watch your step in the ice and recover the pieces within!";

            case 5:
                return "The portal to the Frost Grotto is open! Use your Dash and extra heart to survive the traps and recover the puzzle pieces.";

            case 6:
                return "Amazing work conquering the Frost Grotto! Taking those pieces, I can now bestow upon you the DOUBLE JUMP ability! Press SPACE twice in mid-air to leap to high ledges. The portal to the Magma Caverns is now open—go recover its puzzle pieces!";

            case 7:
                return "Use LEFT SHIFT to Dash and SPACE twice in mid-air to Double Jump! Enter the portal to the Magma Caverns to recover the next set of puzzle pieces.";

            case 8:
                return "Well done conquering the Magma Caverns! Here, take 5 COINS for the village shop so you can stock up on potions. I have opened the portal to the Crystal Chasm. Only two regions remain!";

            case 9:
                return "Don't forget to spend your coins at the shop if you need potions! Step through the portal to the Crystal Chasm whenever you're ready.";

            case 10:
                return "You're unstoppable, Plenguin! Conquering the Crystal Chasm has earned you another +1 MAX HEART for the final stretch. The final portal to the Frozen Summit is now open. Recover the last puzzle pieces to save Penguinland!";

            case 11:
                return "The final portal to the Frozen Summit is open! Use everything you've learned: Dash, Double Jump, and your potions to recover the final puzzle pieces!";

            case 12:
                return "You did it, Plenguin! Every puzzle piece across Penguinland has been restored, and our village forcefield is at full power! The dark machines can no longer harm our home. Thank you, hero! Feel free to revisit any portal across the realm whenever you wish.";

            default:
                return GetTutorialIntroduction();
        }
    }

    public static DialogueChoice[] GetElderChoices(int storyStage)
    {
        if (storyStage <= 1)
        {
            return GetTutorialChoices();
        }

        return new DialogueChoice[]
        {
            new DialogueChoice(
                "How do I use Dash and Double Jump?",
                "Press LEFT SHIFT while moving to Dash forward across gaps. Once unlocked, press SPACE twice in mid-air to Double Jump!",
                false),
            new DialogueChoice(
                "How do I use my inventory and potions?",
                "Use number keys 1-5 to select a slot and Q to use it. Press E near items to pick them up. Jump boost jumps higher, health restores hearts, and invisibility hides you from enemies!",
                false),
            new DialogueChoice(
                "How do I use the teleporters?",
                "Collect all puzzle pieces in a region to unlock its blue ice teleporter back to the village. Once a portal in our hub is opened, you can revisit that region anytime!",
                false)
        };
    }
    public static DialogueChoice[] GetChoices(int number)
    {
        switch (number)
        {
            case 1:
                return new DialogueChoice[]
                {
                    new DialogueChoice(
                        "Of course! I'll see if I can find out what's happening.",
                        "Thank you, friend! I knew I could count on you. Because you have been so kind, I want to tell you something that will help you. If you're looking for something important, don't forget to explore everywhere, even the water!",
                        true),
                    new DialogueChoice(
                        "Have you noticed anything else unusual?",
                        "Not much, unfortunately. Just keep an eye on our friends, okay? OH! I also think I noticed something floating and golden down there in the water.",
                        true),
                    new DialogueChoice(
                        "Sounds like a you problem.",
                        "Oh... I suppose I'll have to figure it out myself. You're a rude little guy aren't you? Good luck finding things you need without my help.",
                        false)
                };

            case 2:
                return new DialogueChoice[]
                {
                    new DialogueChoice(
                        "I'm glad you're okay! I'll be careful.",
                        "Thank you! I hope whatever happened to Frenguin can be fixed.",
                        true),
                    new DialogueChoice(
                        "Was it one of those strange metal machines?",
                        "I think so! I didn't stick around long enough to get a good look.",
                        true),
                    new DialogueChoice(
                        "You're scared of everything, aren't you?",
                        "Well, you try getting shot at on your way to eat fish!",
                        false)
                };

            case 3:
                return new DialogueChoice[]
                {
                    new DialogueChoice(
                        "I'll be careful. You stay safe too!",
                        "Thanks, dude. Hopefully our friends will be back to normal soon.",
                        true),
                    new DialogueChoice(
                        "Do you think someone is controlling them?",
                        "Maybe! They certainly don't seem to be acting like themselves.",
                        true),
                    new DialogueChoice(
                        "Maybe they're just better penguins than you.",
                        "Hey! That's not very nice, dude.",
                        false)
                };

            case 4:
                return new DialogueChoice[]
                {
                    new DialogueChoice(
                        "I'll try to find out what Kenguin is doing.",
                        "Please be careful. I don't think he's himself anymore.",
                        true),
                    new DialogueChoice(
                        "Did you see what the machine was for?",
                        "No, but it didn't look like anything a penguin would normally need.",
                        true),
                    new DialogueChoice(
                        "You're probably imagining things.",
                        "I know what I saw. Never mind, then.",
                        false)
                };

            case 5:
                return new DialogueChoice[]
                {
                    new DialogueChoice(
                        "I'm sorry! I'll keep an eye out for your pebble.",
                        "You would do that for me? That's very kind of you!",
                        true),
                    new DialogueChoice(
                        "Where did you last see it?",
                        "Somewhere near that horrible machine. I'm too scared to go back!",
                        true),
                    new DialogueChoice(
                        "It's just a rock. Get over it.",
                        "Just a rock?! You clearly don't understand penguins.",
                        false)
                };

            case 6:
                return new DialogueChoice[]
                {
                    new DialogueChoice(
                        "I think you might be right about the machines.",
                        "I'm glad someone else has noticed! We need to be careful.",
                        true),
                    new DialogueChoice(
                        "Have you noticed any of the glaciers melting?",
                        "Yes! Some of my favourite waddling spots have disappeared.",
                        true),
                    new DialogueChoice(
                        "Who cares? I like the warmer weather.",
                        "Well, some of us happen to like having ice to stand on.",
                        false)
                };

            case 7:
                return new DialogueChoice[]
                {
                    new DialogueChoice(
                        "Good luck getting home! Please be careful.",
                        "Thank you, dear friend. I hope you have a safe journey too.",
                        true),
                    new DialogueChoice(
                        "Maybe there's another route across the ice.",
                        "That's a good idea! I'll have a look around.",
                        true),
                    new DialogueChoice(
                        "Sounds like you need to get better at jumping.",
                        "Oh, dear. That wasn't particularly helpful.",
                        false)
                };

            case 8:
                return new DialogueChoice[]
                {
                    new DialogueChoice(
                        "Don't worry. I'll try to find out what's happening.",
                        "Oh, thank goodness! It's nice to know someone is trying to help.",
                        true),
                    new DialogueChoice(
                        "Where have you seen the fire?",
                        "Near some of those awful machines. Please watch your step!",
                        true),
                    new DialogueChoice(
                        "You're being a bit dramatic.",
                        "The ice is melting beneath our feet! How am I supposed to react?",
                        false)
                };

            case 9:
                return new DialogueChoice[0];

            default:
                return GetChoices(1);
        }
    }

}
