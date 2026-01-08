namespace InventoryMaintenance
{
	public static class InventoryDB
	{
		private const string Path = @"..\..\..\InventoryItems.dat";

        public static List<InventoryItem> GetItems()
		{
            // create the list
            List<InventoryItem> items = new();

            // Add code here to read the binary file into the List<InventoryItem> object.
            if (!File.Exists(Path))
            {
                File.Create(Path);
            }

            using BinaryReader itemsIn = new BinaryReader(new FileStream(Path, FileMode.OpenOrCreate, FileAccess.Read));

            while (itemsIn.PeekChar() != -1)
            {
                InventoryItem item = new InventoryItem(itemsIn.ReadInt32(), itemsIn.ReadString(), itemsIn.ReadDecimal());
                items.Add(item);
            }


            return items;
		}

		public static void SaveItems(List<InventoryItem> items)
		{
            // Add code here to write the List<InventoryItems> object to a binary file.

            if (!File.Exists(Path))
            {
                File.Create(Path);
            }

            using BinaryWriter itemsOut = new BinaryWriter(new FileStream(Path, FileMode.Create, FileAccess.Write));

            foreach (InventoryItem item in items)
            {
                itemsOut.Write(item.ItemNo);
                itemsOut.Write(item.Description);
                itemsOut.Write(item.Price);
            }

        }
    }
}