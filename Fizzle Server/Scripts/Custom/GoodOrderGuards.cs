using Server.Guilds;
using Server.Items;

namespace Server.Mobiles
{
	public class GoodOrderGuard : BaseShieldGuard
	{
		public override int Keyword => 0x21; // *order shield*
		public override BaseShield Shield => new OrderShield();
        public override int SignupNumber => 1007141; // Sign up with a guild of order if thou art interested.
		public override GuildType Type => GuildType.Order;

        public override bool BardImmune => true;

        [Constructable]
		public GoodOrderGuard()
		{
			// Mount on horse
			new Horse().Rider = this;

			// Remove the default sword
			VikingSword sword = FindItemOnLayer(Layer.OneHanded) as VikingSword;
			if (sword != null)
				sword.Delete();

			// Equip bow instead
			Bow bow = new Bow();
			bow.Movable = false;
			AddItem(bow);

			// Remove the shield
			BaseShield shield = FindItemOnLayer(Layer.TwoHanded) as BaseShield;
			if (shield != null)
				shield.Delete();

			// Add arrows
			Arrow arrows = new Arrow(250);
			arrows.LootType = LootType.Blessed;
			AddItem(arrows);

			// Update skills for archery
			Skills[SkillName.Archery].Base = 120.0;
			Skills[SkillName.Swords].Base = 0.0; // Remove sword skill since using bow
		}

		public GoodOrderGuard( Serial serial ) : base( serial )
		{
		}

        //bounty system here
        public override bool OnDragDrop(Mobile from, Item item)
        {
            try
            {
                return base.OnDragDrop(from, item);

            }
            catch
            {
                return false;
            }
        }
        //end bounty system

		public override void Serialize( GenericWriter writer )
		{
			base.Serialize( writer );

			writer.Write( 0 ); // version
		}

		public override void Deserialize( GenericReader reader )
		{
			base.Deserialize( reader );

			int version = reader.ReadInt();
		}
	}
}
