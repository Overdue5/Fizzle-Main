namespace Server.Items
{
	[Flipable( 0x1db9, 0x1dba )]
	public class NewbieLeatherCap : BaseArmor
	{
		public override int BasePhysicalResistance => 2;
        public override int BaseFireResistance => 4;
        public override int BaseColdResistance => 3;
        public override int BasePoisonResistance => 3;
        public override int BaseEnergyResistance => 3;

        public override int InitMinHits => 20;
        public override int InitMaxHits => 30;

        public override int AosStrReq => 10;
        public override int OldStrReq => 8;

        public override ArmorMaterialType MaterialType => ArmorMaterialType.Leather;
        public override CraftResource DefaultResource => CraftResource.RegularLeather;

        public override ArmorMeditationAllowance DefMedAllowance => ArmorMeditationAllowance.All;

        [Constructable]
		public NewbieLeatherCap() : base( 0x1DB9 )
		{
			Weight = 1.0;
            BaseArmorRating = 10;
			Name = "newbie leather cap";
			Hue = 1053;
		}

		public NewbieLeatherCap( Serial serial ) : base( serial )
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
		}
	}
}