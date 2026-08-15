using System.Collections.Generic;
using TruthOrDare.Models;

namespace TruthOrDare.Config;

/// <summary>The truth and dare default prompt lines</summary>

public static class DefaultPrompts
{
    private static List<PromptEntry>? cached;

    public static IReadOnlyList<PromptEntry> All => cached ??= Build();

    private static List<PromptEntry> Build()
    {
        var prompts = new List<PromptEntry>();
        Add(prompts, PromptKind.Truth, PromptRating.Tame, "tt", TameTruths);
        Add(prompts, PromptKind.Dare, PromptRating.Tame, "td", TameDares);
        Add(prompts, PromptKind.Truth, PromptRating.Spicy, "st", SpicyTruths);
        Add(prompts, PromptKind.Dare, PromptRating.Spicy, "sd", SpicyDares);
        return prompts;
    }

    private static void Add(List<PromptEntry> target, PromptKind kind, PromptRating rating, string prefix, string[] lines)
    {
        for (var i = 0; i < lines.Length; i++)
        {
            target.Add(new PromptEntry
            {
                Id = $"{prefix}{i + 1:D3}",
                Kind = kind,
                Rating = rating,
                Text = lines[i],
                IsDefault = true,
            });
        }
    }

    private static readonly string[] TameTruths =
    {
        "What is the most gil you have ever wasted on something you regret?",
        "Which job did you swear you would never play, and did you cave?",
        "What is the worst nickname anyone has given your character?",
        "Who in this room would you trust to hold your entire inventory?",
        "What is the longest you have gone without leaving your house in game?",
        "Which duty do you quietly dread getting in roulette?",
        "What is the pettiest reason you have ever left a party?",
        "How many alts do you actually have, and be honest?",
        "What is the most embarrassing glamour you wore unironically?",
        "Which expansion made you cry the hardest?",
        "Have you ever pretended to lag to get out of a mechanic?",
        "What is the silliest thing you have ever bought off the market board?",
        "Who is the first person you message when something good happens in game?",
        "What is a piece of gear you keep purely for sentimental reasons?",
        "Have you ever rage quit a savage fight, and how long did the sulk last?",
        "What is your most useless piece of FFXIV knowledge?",
        "Which minion follows you around the most, and why that one?",
        "What is the worst advice you have ever given a sprout?",
        "Have you ever pretended to know a fight you had never done?",
        "What is the most time you have spent in the character creator in one sitting?",
        "Which NPC would you actually want as a housemate?",
        "What is the pettiest grudge you hold against another player?",
        "Have you ever bought a mount purely to show off?",
        "What is the strangest place you have gone AFK and come back to?",
        "Which of your friends' characters do you secretly think is a bit much?",
        "What is a quest you skipped every cutscene of and now regret?",
        "Have you ever lied about your parse?",
        "What is the last thing that made you laugh out loud in this game?",
        "Which crafting class did you level and immediately abandon?",
        "What is your most irrational fear about losing progress?",
        "Have you ever kept a friend waiting because you were sorting your armoury chest?",
        "What is the most gil anyone has ever given you unprompted?",
        "Which venue have you spent the most nights at?",
        "What is a habit of yours that annoys your static?",
        "Have you ever taken a screenshot you refuse to show anyone?",
        "What is the worst thing you have ever said in shout chat by accident?",
        "Which housing ward do you check on far too often?",
        "What is your most controversial opinion about a job's rework?",
        "Have you ever followed someone around just because you liked their glamour?",
        "What would your character do for a living if they were not an adventurer?",
    };

    private static readonly string[] TameDares =
    {
        "Emote /shocked at the person to your left and hold it for ten seconds.",
        "Type your next three messages entirely in lower case with no punctuation.",
        "Change into the ugliest glamour you own and stay in it for the next round.",
        "Do a lap of the room using only /crouch and /doze alternately.",
        "Send a compliment in shout to a total stranger walking past.",
        "Sit on the floor for the rest of this round, no matter what.",
        "Announce a fake achievement in say and commit to the bit.",
        "Let the person to your right pick your next emote and do it immediately.",
        "Say the name of your first ever character out loud in chat.",
        "Do the /dance emote until someone else joins in.",
        "Swap to your least played job for the next two rounds.",
        "Type out your favourite line from a main scenario quest from memory.",
        "Give a dramatic one line review of your least favourite dungeon.",
        "Use /bow to every single person in the room, one at a time.",
        "Post the last screenshot you took, no editing, no excuses.",
        "Speak only in questions until it is your turn again.",
        "Name three people here and rank their glamours out loud.",
        "Do your best impression of a sprout asking for directions.",
        "Stand on the highest thing you can reach and stay there.",
        "Send a genuine thank you to someone who helped you recently.",
        "Change your search info to something the room picks for you.",
        "Do the /panic emote every time someone says your name this round.",
        "Recite the tank stance names for three jobs without looking.",
        "Give the room a thirty second pitch for your favourite mount.",
        "Follow the next person who walks past until they notice.",
        "Say something nice about the person who rolled highest.",
        "Type your next message backwards, one word at a time.",
        "Do the /vpose emote and hold it while someone screenshots you.",
        "Explain your job's rotation as badly as you possibly can.",
        "Tell the room the story of your worst wipe in under twenty words.",
        "Let someone else write your next chat message for you.",
        "Use only emotes, no text, until the next round starts.",
        "Rank the three starting cities and defend your worst placement.",
        "Do the /huh emote at anything anyone says for the next minute.",
        "Give yourself a dramatic title and use it every time you speak.",
        "Whisper a compliment to the person who rolled lowest.",
        "Perform your character's signature move, whatever you decide that is.",
        "Sing the first line of a song from the game, in text, no lyrics lookup.",
        "Pick a person here and copy their exact emote for a whole minute.",
        "Announce your retirement from adventuring, then immediately take it back.",
    };

    private static readonly string[] SpicyTruths =
    {
        "Who here have you thought about more than you would admit?",
        "What is the flirtiest thing you have ever sent in a tell?",
        "Have you ever had a crush on someone purely from their voice in a call?",
        "What is your type, and does anyone in this room fit it?",
        "Have you ever kept a screenshot of someone because you liked how they looked?",
        "What is the boldest thing anyone has ever said to you in game?",
        "Who was the last person you flirted with, and did it work?",
        "What is your most attractive quality, in your own words?",
        "Have you ever pretended not to see a tell to avoid an awkward conversation?",
        "Who here would you want to be stranded in a duty with, just the two of you?",
        "What is the fastest you have ever fallen for someone online?",
        "Have you ever changed your glamour to impress one specific person?",
        "What is something you find attractive that other people find odd?",
        "Have you ever had a rivalry that was really just tension?",
        "Who in this room gives the best compliments?",
        "What is the most forward thing you have done in this game?",
        "Have you ever been jealous of someone else's friendship in game?",
        "What is a compliment you are still thinking about months later?",
        "Have you ever stayed online far too late for one particular person?",
        "Who here do you think would be the biggest flirt if they let themselves?",
        "What is the last thing that genuinely made you blush?",
        "Have you ever caught feelings for someone in a static?",
        "What is your worst habit when you fancy someone?",
        "Who here would you swap places with for a night, and why?",
        "Have you ever reread an old conversation more than once?",
        "What is the most romantic thing anyone has done for you in game?",
        "Have you ever picked a housing plot with someone specific in mind?",
        "What is something you would say to someone here if there were no consequences?",
        "Who here do you find the most intimidating, and is that a bad thing?",
        "Have you ever deliberately lost a roll so someone else could win?",
        "What is the most out of character thing you have done for attention?",
        "Have you ever had a friendship end because one of you wanted more?",
        "Who here would you trust with something you have told nobody?",
        "What is your biggest turn off in a conversation?",
        "Have you ever been the reason someone stayed up all night?",
        "What is the boldest compliment you have ever given?",
        "Who in this room would you pick first for absolutely anything?",
        "Have you ever kept a tell open for hours without replying?",
        "What is something about you that surprises people who get close?",
        "Who here do you wish you had met sooner?",
    };

    private static readonly string[] SpicyDares =
    {
        "Give a genuine compliment to the person you find the most interesting here.",
        "Send a tell to someone in this room saying exactly what you think of them.",
        "Whisper the name of the person you would pick for a second round.",
        "Let the room choose one person for you to sit next to for the rest of the night.",
        "Say the nicest thing you can about the person who rolled highest, out loud.",
        "Do the /blowkiss emote to whoever the room names.",
        "Tell the person to your left one thing you would change about them, kindly.",
        "Give the person who rolled lowest a nickname and use it all night.",
        "Confess one thing you have been holding back from saying to the room.",
        "Pick someone here and describe them in three words, no hedging.",
        "Let the highest roller pick your glamour for the rest of the evening.",
        "Send a flirty tell to the next person who walks into the room.",
        "Do the /embrace emote with whoever the room chooses.",
        "Say out loud who you would want to be paired with next round.",
        "Rank everyone here by who you would trust with a secret, out loud.",
        "Tell the room the last thing you deleted before sending it.",
        "Give the person to your right your most sincere compliment, no jokes.",
        "Let the room pick one person for you to compliment every round tonight.",
        "Do the /sulk emote every time your chosen person speaks this round.",
        "Announce in say who you think is the most charming person present.",
        "Let someone else answer the next truth on your behalf.",
        "Sit as close as the game allows to the person the room picks.",
        "Tell the highest roller one thing you would like them to know.",
        "Do the /dote emote at whoever rolled closest to yours.",
        "Give the room permission to ask you one follow up question, and answer it.",
        "Name the person here you would most like to know better, and say why.",
        "Let the lowest roller pick your next three emotes.",
        "Send the same compliment to three different people and mean it each time.",
        "Tell the person opposite you what you first noticed about them.",
        "Do the /wink emote at everyone in the room, one by one.",
        "Say which two people here you think would get on best, and why.",
        "Let the room pick one thing about your character for you to change tonight.",
        "Give a toast to the person who has made your night best so far.",
        "Tell someone here something you have thought but never said.",
        "Let the asker pick anyone in the room for you to compliment properly.",
        "Do the /kneel emote to the person the room chooses and say something kind.",
        "Say which person here you would pick to have your back in anything.",
        "Give the person who rolled second highest a genuine apology for nothing at all.",
        "Tell the room one thing that would win you over instantly.",
        "Pick the person you would most want to sit out a round with and say so.",
    };
}
