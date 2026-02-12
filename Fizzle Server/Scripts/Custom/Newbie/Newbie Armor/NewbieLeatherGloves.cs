namespace Server.Items
{
	[Flipable]
	public class NewbieLeatherGloves : BaseArmor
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
		public NewbieLeatherGloves() : base( 0x13C6 )
		{
			Weight = 1.0;
            BaseArmorRating = 10;
			Name = "newbie leather gloves";
			Hue = 1053;
		}

		public NewbieLeatherGloves( Serial serial ) : base( serial )
		{
		}

		public override void Serialize( GenericWriter writer )
		{
			base.Serialize( writer );
			writer.Write( 0 );
		}

		public override void Deserialize( GenericReader reader )
		{
			base.Deserialize( reader );
			int version = reader.ReadInt();
		}
	}
}