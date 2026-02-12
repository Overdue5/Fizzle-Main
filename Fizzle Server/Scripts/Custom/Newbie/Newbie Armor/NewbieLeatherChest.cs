namespace Server.Items
{
	[Flipable( 0x13cc, 0x13d3 )]
	public class NewbieLeatherChest : BaseArmor
	{
		public override int BasePhysicalResistance => 2;
        public override int BaseFireResistance => 4;
        public override int BaseColdResistance => 3;
        public override int BasePoisonResistance => 3;
        public override int BaseEnergyResistance => 3;

        public override int InitMinHits => 20;
        public override int InitMaxHits => 30;

        public override int AosStrReq => 15;
        public override int OldStrReq => 10;

        public override ArmorMaterialType MaterialType => ArmorMaterialType.Leather;
        public override CraftResource DefaultResource => CraftResource.RegularLeather;

        public override ArmorMeditationAllowance DefMedAllowance => ArmorMeditationAllowance.All;

        [Constructable]
		public NewbieLeatherChest() : base( 0x13CC )
		{
			Weight = 5.0;
            BaseArmorRating = 15;
			Name = "newbie leather chest";
			Hue = 1053;
		}

		public NewbieLeatherChest( Serial serial ) : base( serial )
		{
		}

		public override void Serialize( GenericWriter writer )
		{
			base.Serialize( writer );
			writer.Write( 0 );
		}

		public override void Deserialize(GenericReader reader)
		{
			base.Deserialize( reader );
			int version = reader.ReadInt();

			if ( Weight == 1.0 )
				Weight = 5.0;
		}
	}
}