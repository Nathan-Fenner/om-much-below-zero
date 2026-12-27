using MonoMod;
using Quintessential;
using System.Collections.Generic;
using System.Linq;

[MonoModPatch("Campaigns")]
class patch_Campaigns
{


    [MonoModIgnore]
    private extern static void orig_AddItemToChapter(Campaign campaign, int chapter, string itemId, LocString itemName, CampaignItemType itemType, Maybe<Tip> tip, Maybe<Puzzle> puzzle, MusicTrack track, Sound fanfare, UnlockRequirement requirement);


    private static void patch_AddItemToChapter(Campaign campaign, int chapter, string itemId, LocString itemName, CampaignItemType itemType, Maybe<Tip> tip, Maybe<Puzzle> puzzle, MusicTrack track, Sound fanfare, UnlockRequirement requirement)
    {
        orig_AddItemToChapter(campaign, chapter, itemId, itemName, itemType, tip, puzzle, track, fanfare, requirement);
    }
}