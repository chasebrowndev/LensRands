using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LensRands.Content.Buffs;
using LensRands.Systems;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace LensRands.Content.Items.Consumable
{
    public class ForeignFruit : ModItem
    {
        public override string Texture => LensRands.AssetsPath + "Items/Consumable/Fruit";
        public override void SetDefaults()
        {
            Item.width = 16;
            Item.height = 16;
            Item.value = Item.buyPrice(0, 0, 2, 50);
            Item.rare = ItemRarityID.Orange;
            Item.useAnimation = 5;
            Item.useTime = 5;
            Item.useStyle = ItemUseStyleID.EatFood;
            Item.consumable = false;
            Item.buffType = ModContent.BuffType<ForeignFruitDebuff>();
            Item.buffTime = 120 * 60;
        }

        public override bool CanUseItem(Player player)
        {
            if(player.HasBuff(ModContent.BuffType<ForeignFruitDebuff>()))
            {
                return false;
            }
            return true;
        }

        public override void OnConsumeItem(Player player)
        {
            player.Heal((int)Math.Floor(player.statLifeMax2 * 0.75f));
        }

    }

    public class ForeignFruitDebuff : ModBuff
    {

        public override string Texture => LensRands.AssetsPath + "Buffs/FruitDown";

        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
            BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
        }
    }
}
