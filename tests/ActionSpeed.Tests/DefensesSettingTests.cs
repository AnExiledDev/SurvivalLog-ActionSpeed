using ActionSpeed.Core;
using Xunit;

namespace ActionSpeed.Tests;

/// <summary>
/// Up to 0.9.3, loading, upgrading and modding a defensive device ran at the Repairs speed. They have their own
/// Defenses setting now, which follows [Defense] All and Everything. A player who updates must keep the speed those
/// actions had, so a file saved before Defenses existed gets it set to that speed.
/// </summary>
public class DefensesSettingTests
{
    /// <summary>A settings file as 0.9.3 wrote it: group settings, but no Defenses in [Defense].</summary>
    private const string File093 = """
        ## Settings file was created by plugin Action Speed v0.9.3

        [Actions]

        Everything = 1
        Other = 0
        FullBenefits = true

        [Building]

        All = 0
        Repairs = 4
        Reinforcing = 0

        [Defense]

        All = 0
        Traps = 0
        Throwing = 0
        """;

    [Fact]
    public void Repairs_set_and_no_defenses_key_gives_defenses_the_repairs_speed()
    {
        Assert.Equal(4f, LegacySettings.DefensesFromRepairs(File093));
    }

    [Fact]
    public void The_kept_speed_is_what_defensive_devices_get_once_set()
    {
        var speeds = GroupSpeeds.Resolve(new ConfiguredSpeeds(1f, new Dictionary<string, float>(),
            new Dictionary<Group, float> { [Group.Repairs] = 4f, [Group.Defenses] = LegacySettings.DefensesFromRepairs(File093)!.Value }));

        Assert.Equal(speeds[Group.Repairs], speeds[Group.Defenses]);
    }

    [Theory]
    [InlineData("Defenses = 0")]
    [InlineData("Defenses = 2")]
    public void A_file_that_already_has_defenses_keeps_it(string line)
    {
        Assert.Null(LegacySettings.DefensesFromRepairs(File093.Replace("Throwing = 0", $"Throwing = 0\n{line}")));
    }

    [Fact]
    public void A_fresh_install_has_nothing_to_keep()
    {
        Assert.Null(LegacySettings.DefensesFromRepairs(""));
    }

    [Fact]
    public void The_building_all_speed_is_kept_when_repairs_followed_it()
    {
        var file = File093.Replace("Repairs = 4", "Repairs = 0").Replace("[Building]\n\nAll = 0", "[Building]\n\nAll = 3");

        Assert.Equal(3f, LegacySettings.DefensesFromRepairs(file));
    }

    [Fact]
    public void Nothing_is_written_when_repairs_followed_everything()
    {
        var file = File093.Replace("Repairs = 4", "Repairs = 0").Replace("Everything = 1", "Everything = 2");

        Assert.Null(LegacySettings.DefensesFromRepairs(file));
    }

    [Fact]
    public void Nothing_is_written_when_defense_all_already_gives_the_repairs_speed()
    {
        Assert.Null(LegacySettings.DefensesFromRepairs(File093.Replace("[Defense]\n\nAll = 0", "[Defense]\n\nAll = 4")));
    }

    [Fact]
    public void A_repairs_speed_below_zero_counts_as_following_the_section()
    {
        Assert.Null(LegacySettings.DefensesFromRepairs(File093.Replace("Repairs = 4", "Repairs = -1")));
    }

    [Fact]
    public void A_file_from_before_the_groups_is_left_to_the_old_move()
    {
        const string preGroups = """
            [Actions]

            RepairFurniture = 4
            Other = 1
            """;

        Assert.Null(LegacySettings.DefensesFromRepairs(preGroups));
    }
}
