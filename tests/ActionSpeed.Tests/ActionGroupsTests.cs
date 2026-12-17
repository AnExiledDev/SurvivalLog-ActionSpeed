using ActionSpeed.Core;
using Xunit;

namespace ActionSpeed.Tests;

public class ActionGroupsTests
{
    private const int FurnitureUse = 0;
    private const int FoodType = 1;
    private const int RestType = 2;
    private const int LeisureType = 3;
    private const int QuietType = 5;
    private const int OtherType = 8;
    private const int WorkType = 10;

    private const int FoodItem = 1;
    private const int DrugItem = 2;
    private const int ToyItem = 5;
    private const int CollectibleItem = 19;
    private const int Fruit = 6;
    private const int Snack = 7;
    private const int SoftDrink = 9;
    private const int Meat = 2;

    private static Group Of(int id, int type, bool isReading = false, string effect = "", int category = 0, int subCategory = 0) =>
        ActionGroups.Of(new ActionRow(id, "action", type, 600f, isReading, effect, category, subCategory));

    [Fact]
    public void Reading_wins_over_effect_item_and_type_because_books_are_spread_over_many_types_and_items()
    {
        Assert.Equal(Group.Reading, Of(100002506, FoodType, isReading: true, category: FoodItem));
        Assert.Equal(Group.Reading, Of(100060001, OtherType, isReading: true, effect: "Action/Install_Trap"));
    }

    [Fact]
    public void A_fixed_id_wins_even_over_the_reading_pose()
    {
        // Play Army Chess uses the reading pose, but it is a board game.
        Assert.Equal(Group.Games, Of(100041025, FoodType, isReading: true, category: ToyItem));
    }

    [Fact]
    public void A_fixed_action_is_placed_by_its_id_whatever_its_game_type()
    {
        Assert.Equal(Group.Toilet, Of(112, OtherType));
        Assert.Equal(Group.Sleep, Of(5, RestType));
        Assert.Equal(Group.Cleaning, Of(254, RestType));
    }

    [Fact]
    public void A_family_sharing_one_effect_is_placed_by_that_effect()
    {
        Assert.Equal(Group.Unpacking, Of(100030001, FurnitureUse, effect: "Action/Item_Generate_BagFurniture"));
        Assert.Equal(Group.Traps, Of(100060001, OtherType, effect: "Action/Install_Trap"));
        Assert.Equal(Group.Throwing, Of(100070001, OtherType, effect: "Action/Throw_Molotov"));
    }

    [Theory]
    [InlineData(FoodItem, Snack, Group.Snacks)]
    [InlineData(FoodItem, Fruit, Group.Snacks)]
    [InlineData(FoodItem, Meat, Group.Meals)]
    [InlineData(FoodItem, SoftDrink, Group.Drinks)]
    [InlineData(DrugItem, 0, Group.Medicine)]
    public void An_item_action_is_placed_by_what_the_item_is(int category, int subCategory, Group expected)
    {
        Assert.Equal(expected, Of(100050001, FoodType, category: category, subCategory: subCategory));
    }

    [Fact]
    public void Taking_a_collectible_apart_is_salvaging_but_using_it_another_way_falls_back_to_its_type()
    {
        Assert.Equal(Group.Salvaging, Of(100024001, FurnitureUse, category: CollectibleItem));
        Assert.Equal(Group.Relaxing, Of(100024002, 3, category: CollectibleItem));
    }

    [Fact]
    public void An_action_no_rule_places_falls_back_by_its_game_type_and_else_to_other()
    {
        Assert.Equal(Group.Nap, Of(2999, RestType));
        Assert.Equal(Group.Meals, Of(2999, FoodType));
        Assert.Equal(Group.Other, Of(2999, OtherType));
        Assert.Equal(Group.Other, Of(2999, FurnitureUse));
    }

    [Theory]
    [InlineData(253, RestType, Group.Nap)] // resting on the sofa or recliner, a half hour nap since 1.2
    [InlineData(9406, QuietType, Group.Workouts)] // Pull-ups
    [InlineData(9407, QuietType, Group.Workouts)] // Climb the Monkey Bars
    [InlineData(9402, LeisureType, Group.Games)] // Playing pool
    [InlineData(7187, LeisureType, Group.Games)] // Play foosball
    [InlineData(7188, WorkType, Group.Games)] // Throw Large Paper Airplane
    [InlineData(9408, WorkType, Group.Demolishing)] // Scrap
    [InlineData(9150, WorkType, Group.Reinforcing)] // Apply Door Armor
    [InlineData(9191, RestType, Group.Other)] // Use Radio, on the military radio
    [InlineData(9301, FurnitureUse, Group.Projects)] // Upgrade breeding furniture
    [InlineData(7186, FurnitureUse, Group.Drones)] // Drone Recon
    [InlineData(7108, OtherType, Group.BreakingIn)] // Unlock with Key
    [InlineData(7170, OtherType, Group.Inspecting)] // Inspect
    [InlineData(7111, WorkType, Group.BreakingIn)] // Cut open, on a gate
    public void Actions_added_in_1_2_land_with_their_kind_instead_of_where_their_game_type_drops_them(int id, int type, Group expected)
    {
        Assert.Equal(expected, Of(id, type));
    }

    [Theory]
    [InlineData(9132, WorkType, "Action/TowerDevice_Reload")] // Load
    [InlineData(9133, WorkType, "Action/TowerDevice_Reload")] // Reload All
    [InlineData(9138, WorkType, "Action/TowerDevice_Reload")] // Restock one box
    [InlineData(9134, WorkType, "Action/TowerDevice_Upgrade")] // Upgrade Device
    [InlineData(9160, WorkType, "Action/TowerDevice_Mod")] // Install Extended Magazine
    [InlineData(9177, WorkType, "Action/TowerDevice_Mod")] // Remove Mod 2
    [InlineData(9136, OtherType, "Action/TowerDevice_SetLightAim")] // Set Light Target
    [InlineData(9180, OtherType, "Action/Default_OpenBag")] // Store/Retrieve Ammo, at the Ammo Depot
    public void Loading_upgrading_and_modding_a_defense_follows_the_defenses_speed_instead_of_repairs(int id, int type, string effect)
    {
        Assert.Equal(Group.Defenses, Of(id, type, effect: effect));
    }

    [Fact]
    public void Repairing_a_defense_is_still_a_repair_and_other_bags_are_still_searched()
    {
        Assert.Equal(Group.Repairs, Of(9121, WorkType, effect: "Action/TowerDevice_Repair"));
        Assert.Equal(Group.Repairs, Of(9152, WorkType, effect: "Action/DoorArmor_Repair"));
        Assert.Equal(Group.Searching, Of(1919, OtherType, effect: "Action/Default_OpenBag"));
        Assert.Equal("Defense/Defenses", ActionGroups.Label(Group.Defenses));
    }

    [Fact]
    public void The_veterans_building_work_is_a_project_whatever_its_id()
    {
        Assert.Equal(Group.Projects, Of(7121, FurnitureUse, effect: "Action/VetBuildWork"));
        Assert.Equal(Group.Projects, Of(7145, FurnitureUse, effect: "Action/VetBuildWork"));
    }

    [Theory]
    [InlineData(9261, RestType, "Action/Pet_Nap")]
    [InlineData(9266, FoodType, "Action/Pet_Eat")]
    [InlineData(9265, LeisureType, "Action/Pet_Timed")]
    [InlineData(9302, RestType, "Action/Pet_Timed")]
    [InlineData(9260, RestType, "Action/Pet_Sleep")]
    public void A_pets_own_naps_and_meals_do_not_follow_your_nap_or_meal_speed(int id, int type, string effect)
    {
        Assert.Equal(Group.Other, Of(id, type, effect: effect));
    }

    [Fact]
    public void Every_group_has_one_setting_in_exactly_one_section()
    {
        var placed = ActionGroups.Sections.SelectMany(section => section.Groups).Append(Group.Other).ToList();

        Assert.Equal(Enum.GetValues<Group>().OrderBy(group => group), placed.OrderBy(group => group));
        Assert.Equal(ActionGroups.ActionsSection, ActionGroups.SectionOf(Group.Other));
        Assert.Equal("Leisure/Reading", ActionGroups.Label(Group.Reading));
    }
}
