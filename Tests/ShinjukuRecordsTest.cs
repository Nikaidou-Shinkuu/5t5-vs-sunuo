// Strict C# 5.0 headless unit test suite for ShinjukuRecordData (clear times, dual-ending badges, JSON round-trip).
using System;
using WarGod.Core;

public static class ShinjukuRecordsTest
{
    private static void Assert(bool cond, string msg)
    {
        if (!cond) throw new Exception("ASSERT_FAIL: " + msg);
    }

    public static int Main()
    {
        try
        {
            RunAll();
            Console.WriteLine("SHINJUKU_RECORDS_TEST_PASS");
            return 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine("FAIL: " + ex.Message);
            return 1;
        }
    }

    private static void RunAll()
    {
        ShinjukuRecordData rec = new ShinjukuRecordData();
        Assert(rec.ClearedRoundCount() == 0, "Starts with 0 cleared rounds");
        Assert(rec.DualEndingBadgeCount() == 0 && rec.TotalBadgeCount() == 0, "Starts with 0 badges");
        Assert(ShinjukuRecordData.FormatTime(0f) == "--:--", "Zero time formats as --:--");
        Assert(ShinjukuRecordData.FormatTime(84.35f) == "01:24.35", "84.35s formats as 01:24.35");

        // 1. Round clear counts and shortest-time update logic
        bool nb1 = rec.RecordRoundClear(1, 52.40f);
        Assert(nb1 && rec.roundClears[0] == 1 && Math.Abs(rec.roundBestSec[0] - 52.40f) < 0.01f, "First R1 clear sets best time");
        bool nb2 = rec.RecordRoundClear(1, 61.10f);
        Assert(!nb2 && rec.roundClears[0] == 2 && Math.Abs(rec.roundBestSec[0] - 52.40f) < 0.01f, "Slower R1 clear preserves best time");
        bool nb3 = rec.RecordRoundClear(1, 41.25f);
        Assert(nb3 && rec.roundClears[0] == 3 && Math.Abs(rec.roundBestSec[0] - 41.25f) < 0.01f, "Faster R1 clear overwrites best time");

        rec.RecordRoundClear(12, 95.80f);
        rec.RecordRoundClear(13, 118.60f);
        Assert(rec.ClearedRoundCount() == 3, "3 distinct rounds cleared");
        Assert(ShinjukuRecordData.GetRoundTitle(1) == "第 1 战 · 五条悟", "R1 title matches");
        Assert(ShinjukuRecordData.GetRoundTitle(13) == "隐藏彩蛋 · 漫威联动", "R13 title matches");

        // 2. Full gauntlet shortest time
        Assert(rec.RecordFullGauntletClear(612.50f), "First gauntlet sets best");
        Assert(!rec.RecordFullGauntletClear(650.00f), "Slower gauntlet keeps previous best");
        Assert(rec.RecordFullGauntletClear(540.12f), "Faster gauntlet beats previous best");
        Assert(rec.fullGauntletClears == 3 && Math.Abs(rec.bestFullGauntletSec - 540.12f) < 0.01f, "Gauntlet count & best exact");

        // 3. Dual ending badges + Marvel bonus badge & defeats
        Assert(rec.RecordEnding(1), "First Canon ending unlocks badge");
        Assert(!rec.RecordEnding(1), "Second Canon ending is not newly unlocked");
        Assert(rec.DualEndingBadgeCount() == 1 && rec.endingCanonCount == 2, "Canon ending tracked");
        Assert(rec.RecordEnding(2), "First IF ending unlocks second dual badge");
        Assert(rec.DualEndingBadgeCount() == 2 && rec.TotalBadgeCount() == 2, "Dual endings 2/2 unlocked");
        Assert(rec.RecordEnding(3), "Marvel crossover unlocks bonus 3rd badge");
        Assert(rec.TotalBadgeCount() == 3 && rec.totalVictories == 4, "Total badges 3/3 and victories 4");
        rec.RecordDefeat();
        rec.RecordDefeat();
        Assert(rec.totalDefeats == 2, "Defeats incremented");

        // 4. JSON round-trip fidelity (including unknown extra field resilience)
        string json = rec.ToJson();
        Assert(json.Contains("\"endingCanonUnlocked\": true"), "JSON contains Canon badge");
        Assert(json.Contains("\"endingIfUnlocked\": true"), "JSON contains IF badge");
        Assert(json.Contains("\"endingMarvelUnlocked\": true"), "JSON contains Marvel badge");
        ShinjukuRecordData loaded = ShinjukuRecordData.FromJson(json);
        Assert(loaded.version == 1, "Version round-tripped");
        Assert(loaded.roundClears[0] == 3 && Math.Abs(loaded.roundBestSec[0] - 41.25f) < 0.01f, "R1 round-tripped");
        Assert(loaded.roundClears[11] == 1 && Math.Abs(loaded.roundBestSec[11] - 95.80f) < 0.01f, "R12 round-tripped");
        Assert(loaded.roundClears[12] == 1 && Math.Abs(loaded.roundBestSec[12] - 118.60f) < 0.01f, "R13 round-tripped");
        Assert(loaded.fullGauntletClears == 3 && Math.Abs(loaded.bestFullGauntletSec - 540.12f) < 0.01f, "Gauntlet round-tripped");
        Assert(loaded.endingCanonUnlocked && loaded.endingCanonCount == 2, "Canon round-tripped");
        Assert(loaded.endingIfUnlocked && loaded.endingIfCount == 1, "IF round-tripped");
        Assert(loaded.endingMarvelUnlocked && loaded.endingMarvelCount == 1, "Marvel round-tripped");
        Assert(loaded.totalVictories == 4 && loaded.totalDefeats == 2, "Win/loss counts round-tripped");

        // 5. Corrupt/empty JSON returns clean default without throwing
        ShinjukuRecordData empty = ShinjukuRecordData.FromJson("");
        Assert(empty.ClearedRoundCount() == 0 && empty.roundBestSec.Length == ShinjukuRecordData.ROUND_COUNT, "Empty JSON safe");
        ShinjukuRecordData bad = ShinjukuRecordData.FromJson("{ \"roundClears\": [1, 2, broken!");
        Assert(bad.ClearedRoundCount() == 0 && bad.roundBestSec.Length == ShinjukuRecordData.ROUND_COUNT, "Corrupt JSON safe");
    }
}
