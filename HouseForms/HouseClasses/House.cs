using System.IO;
namespace HouseClasses
{
    public enum HomeType
    {
        aparment = 0,
        garden = 1,
        dublex = 2,
        selfcontained = 3
    }

    public class RealEstateNO{
        public static int BaseRealestateNO = 11111;

        public static void ReadLastRealEstateNO()
        {
            string projectDirectory = Directory.GetParent(Environment.CurrentDirectory).Parent.Parent.FullName;
            string[] readRentLine = File.ReadAllLines(projectDirectory + "\\kiralik.txt");
            string[] readSaleLine = File.ReadAllLines(projectDirectory + "\\satilik.txt");

            int lastSaleNO = 0;
            int lastRentNO = 0;

            if(readSaleLine.Length > 0 && readSaleLine != null)
            {
                lastSaleNO = Convert.ToInt32(readSaleLine[readSaleLine.Length - 1].Split("//")[0].Trim().ToString());
            }
            if (readRentLine.Length > 0 && readRentLine != null)
            {
                lastRentNO = Convert.ToInt32(readRentLine[readRentLine.Length - 1].Split("//")[0].Trim().ToString());
            }

            if(lastRentNO > lastSaleNO && lastRentNO >  RealEstateNO.BaseRealestateNO)
            {
                RealEstateNO.BaseRealestateNO = lastRentNO;
            }
            else if (lastSaleNO > lastRentNO && lastSaleNO > RealEstateNO.BaseRealestateNO)
            {
                RealEstateNO.BaseRealestateNO = lastSaleNO;
            }

        }
    }

    public class House
    {
        int realestateNO;
        int roomCount;
        int floorNO;
        int area;

        string district;

        bool isActive = true;

        HomeType type;
        DateTime buildDate;


        public House(int _roomCount, int _floorNO, int _area, string _district)
        {
            RealEstateNO.BaseRealestateNO += 1;
            this.realestateNO = RealEstateNO.BaseRealestateNO;
            this.roomCount = _roomCount;
            this.floorNO = _floorNO;
            this.area = _area;
            this.district = _district;
            this.buildDate = new DateTime(1920, 4, 23);
            AddLOG("Ev Oluşturuldu", "CREATE");
        }
        public House(int _roomCount, int _floorNO, int _area, string _district,string _type)
        {
            RealEstateNO.BaseRealestateNO += 1;
            this.realestateNO = RealEstateNO.BaseRealestateNO;
            this.roomCount = _roomCount;
            this.floorNO = _floorNO;
            this.area = _area;
            this.district = _district;
            this.buildDate = new DateTime(1920, 4, 23);
            this.type = findHomeType(_type);
            AddLOG("Ev Oluşturuldu", "CREATE");
        }
        public House(int _roomCount, int _floorNO, int _area, string _district,string _type, DateTime _buildTime)
        {
            RealEstateNO.BaseRealestateNO += 1;
            this.realestateNO = RealEstateNO.BaseRealestateNO;
            this.roomCount = _roomCount;
            this.floorNO = _floorNO;
            this.area = _area;
            this.district = _district;
            this.buildDate = _buildTime;
            this.type = findHomeType(_type);
            AddLOG("Ev Oluşturuldu", "CREATE");
        }

        public int GetRealestateNO() { return this.realestateNO; }
        public int GetRoomCount() { return this.roomCount; }
        public int GetFloorNO() { return this.floorNO; }
        public int GetArea() { return this.area; }
        public string GetDistrict() { return this.district; }
        public bool GetIsActive() { return this.isActive; }
        public HomeType GetHomeType() { return this.type; }
        public DateTime GetBuildDate() { return this.buildDate; }

        public void SetRealestateNO(int _realEstateNO) {
            this.AddLOG(string.Format("Emlak Numarası Değiştirildi, Yeni Numara: {0}", _realEstateNO), "UPDATE");
            this.realestateNO =  _realEstateNO;
        }
        public void SetRoomCount(int _roomCount) {
            if(_roomCount < 0)
            {
                this.roomCount = 0;
                AddLOG("Negatif Oda Sayısı", "ERROR");
            }
            else
            {
                AddLOG("Oda Sayısı Değişitirildi", "UPDATE");
                this.roomCount = _roomCount;
            }
           
        }
        public void SetFloorNO(int _floorNO) {
            if (_floorNO < 0)
            {
                this.floorNO = 0;
                AddLOG("Negatif Kat Numarası Sayısı", "ERROR");
            }
            else
            {
                AddLOG("Kat Numarası Değişitirildi", "UPDATE");
                this.floorNO = _floorNO;
            }
           
        }
        public void SetArea(int _area) {
            if(_area < 0)
            {
                this.floorNO = 0;
                AddLOG("Negatif Alan", "ERROR");
            }
            else
            {
                AddLOG("Alan Değiştirildi", "UPDATE");
                this.area = _area;
            }
            
        }
        public void SetDistrict(string _district) { this.district = _district; }
        public void SetIsActive(bool _isActive) { 
            this.isActive = _isActive;
            this.AddLOG("Durum Değiştirildi", "UPDATE");
        }
        public void SetHomeType(HomeType _type) { this.type = _type; }
        public void SetBuildDate(int _year, int _month, int _day) { this.buildDate = new DateTime(_year, _month, _day); }

        public int CalculateAge()
        {
            DateTime now = DateTime.Now;
            DateTime build = new DateTime(this.buildDate.Year, this.buildDate.Month, this.buildDate.Day);
            TimeSpan ts = now - build;
            int calculateage = (ts.Days) / 365;
            return calculateage;

        }

        public virtual string HomeDetails()
        {
            string details =
                string.Format("{0} Semtindeki {1} numaralı binanın alanı {2:f}metrekaredir ve {3} odası vardır. Yapım Tarihi {4:D}",
                this.district, this.floorNO, this.area, this.roomCount, this.buildDate);

            return details;
        }

        public int CalculatePrice() 
        {
            string projectDirectory = Directory.GetParent(Environment.CurrentDirectory).Parent.Parent.FullName;
            string line;

            int roam_cost = 200;

            StreamReader sr = new StreamReader(projectDirectory + "\\roam_coast.txt");
            line = sr.ReadLine();
            while (line != null)
            {
                string[] values = line.Split("=");
                if (values[0].ToString().Trim() == "room_cost")
                {
                    roam_cost = Convert.ToInt32(values[1].ToString());
                }
                line = sr.ReadLine();
            }
            sr.Close();
            int price = roam_cost * this.roomCount;
            return price;
        }

        private HomeType findHomeType(string _type)
        {
            HomeType findType = HomeType.garden;
            switch (_type.ToString())
            {
                case "aparment":
                    findType = HomeType.aparment;
                    break;
                case "garden":
                    findType = HomeType.garden;
                    break;
                case "dublex":
                    findType = HomeType.dublex;
                    break;
                case "selfcontained":
                    findType = HomeType.selfcontained;
                    break;
            }
            return findType;
        }

        public bool AddLOG(string description, string operation)
        {
            bool isSucces = false;
            string projectDirectory = Directory.GetParent(Environment.CurrentDirectory).Parent.Parent.FullName;
            string[] readLine = File.ReadAllLines(projectDirectory+"\\LOG.txt");

            string LOGSstr = "";
            foreach(var item in readLine)
            {
                LOGSstr += item.ToString() + "\n";
            }

            DateTime now = DateTime.Now;
            LOGSstr += string.Format("{0} // [{1:D}] - {2} - {3}",this.realestateNO, now, operation, description);
            File.WriteAllText(projectDirectory + "\\LOG.txt", LOGSstr);
            return isSucces;
        }

    }

}
