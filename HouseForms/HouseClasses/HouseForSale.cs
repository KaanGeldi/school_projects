namespace HouseClasses
{
    public class HouseForSale : House
    {
        int salesPrice;

        public HouseForSale(int _roomCount, int _floorNO, int _area, string _district) : base(_roomCount, _floorNO, _area, _district) {
            this.AddLOG("Satılık Eve Dönüştürüldü", "UPDATE");
        }
        public HouseForSale(int _roomCount, int _floorNO, int _area, string _district, string _type) : base(_roomCount, _floorNO, _area, _district,_type)
        {
            this.AddLOG("Satılık Eve Dönüştürüldü", "UPDATE");
        }
        public HouseForSale(int _roomCount, int _floorNO, int _area, string _district, string _type,DateTime _buildTime) : base(_roomCount, _floorNO, _area, _district, _type, _buildTime)
        {
            this.AddLOG("Satılık Eve Dönüştürüldü", "UPDATE");
        }
        public HouseForSale(int _roomCount, int _floorNO, int _area, string _district, string _type, DateTime _buildTime, int _salesPrice) : base(_roomCount, _floorNO, _area, _district, _type, _buildTime)
        {
            this.salesPrice = _salesPrice;
            this.AddLOG("Satılık Eve Dönüştürüldü", "UPDATE");
        }


        public int GetSalesPrice() { return this.salesPrice; }
        public void SetSalesPrice(int _salesPrice) {
            if(_salesPrice < 0)
            {
                this.salesPrice = 0;
                this.AddLOG("Negatif Satılık Ücreti", "ERROR");
            }
            else {
                this.AddLOG("Satılık Ücreti Değiştirildi", "UPDATE");
                this.salesPrice = _salesPrice;
            }
             
        }

        public override string HomeDetails()
        {
            string details =
                string.Format("SATILIK {0}, Ev {1} Semtinde {2}metrekare  ve {3} odalı. Satış Ücreti {4}",
                this.GetHomeType(), this.GetDistrict(),  this.GetArea(), this.GetRoomCount(),this.salesPrice);

            return details;
        }

    }
}
