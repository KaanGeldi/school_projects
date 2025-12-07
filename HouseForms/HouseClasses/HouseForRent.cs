namespace HouseClasses
{
    public class HouseForRent : House
    {
        int deposit;
        int rentalPrice;


        public HouseForRent(int _roomCount, int _floorNO, int _area, string _district) : base(_roomCount, _floorNO, _area, _district) {
            this.AddLOG("Kiralık Eve Dönüştürüldü", "UPDATE");
        }
        public HouseForRent(int _roomCount, int _floorNO, int _area, string _district,string _type) : base(_roomCount, _floorNO, _area, _district,_type)
        {
            this.AddLOG("Kiralık Eve Dönüştürüldü", "UPDATE");
        }

        public HouseForRent(int _roomCount, int _floorNO, int _area, string _district, string _type,DateTime _buildTime) : base(_roomCount, _floorNO, _area, _district, _type,_buildTime)
        {
            this.AddLOG("Kiralık Eve Dönüştürüldü", "UPDATE");
        }

        public HouseForRent(int _roomCount, int _floorNO, int _area, string _district, string _type, DateTime _buildTime, int _deposit, int rentalPrice) : base(_roomCount, _floorNO, _area, _district, _type, _buildTime)
        {
            this.deposit = _deposit;
            this.rentalPrice = rentalPrice;
            this.AddLOG("Kiralık Eve Dönüştürüldü", "UPDATE");
        }

        public int GetDeposit() { return this.deposit; }
        public int GetRentalPrice() { return this.rentalPrice; }

        public void SetDeposit(int _deposit)
        {
            if(_deposit < 0)
            {
                this.deposit = 0;
                this.AddLOG("Negatif Depozito", "ERROR");
            }
            else
            {
                this.AddLOG("Depozito Değiştirildi", "UPDATE");
                this.deposit = _deposit;

            }
        }

        public void SetRentalPrice(int _rentalPrice)
        {
            if(_rentalPrice < 0)
            {
                this.rentalPrice = 0;
                this.AddLOG("Negaif Kiralık Ücreti ", "Error");
            }
            else
            {
                this.AddLOG("Kiralık Ücreti Değiştirildi", "UPDATE");
                this.rentalPrice = _rentalPrice;
            }
        }

        public override string HomeDetails()
        {
            string details =
                string.Format("KİRALIK {0}, {1} Semtinde {2}metrekare ve {3} odalı. Kira Ücreti {4} Depozito ücreti {5}",
                this.GetHomeType(), this.GetDistrict(), this.GetArea(), this.GetRoomCount(), this.rentalPrice,this.deposit);

            return details;
        }
    }

}
