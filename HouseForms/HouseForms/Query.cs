using HouseClasses;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace HouseForms
{
    public partial class Query : Form
    {
        public static House[] H = new House[1000];
        public static int HID = 0;

        public static House selectedItem;

        public int[] listedItemList;

        public Query()
        {
            InitializeComponent();
        }

        private void Query_Load(object sender, EventArgs e)
        {
            LoadHouses();
            loadDistrict();
            loadHomeType();
            loadDatas();
            districtBox.SelectedIndex = -1;
            homeTypeBox.SelectedIndex = -1;
        }

        private void queryBtn_Click(object sender, EventArgs e)
        {
            itemList.Items.Clear();
            editBtn.Enabled = false;

            LoadHouses();

            if (rentCheckbox.Checked || salesCheckbox.Checked)
            {
                if (checkNumber(minPrice.Text.ToString()) && checkNumber(maxPrice.Text.ToString()))
                {
                    int minPriceValue = Convert.ToInt32(minPrice.Text.ToString());
                    int maxPriceValue = Convert.ToInt32(maxPrice.Text.ToString());
                    if (maxPriceValue >= minPriceValue)
                    {
                        if (checkNumber(maxArea.Text.ToString()) && checkNumber(minArea.Text.ToString()))
                        {
                            int minAreaValue = Convert.ToInt32(minArea.Text.ToString());
                            int maxAreaValue = Convert.ToInt32(maxArea.Text.ToString());

                            if (maxAreaValue >= minAreaValue)
                            {
                                int minRoomCountValue = Convert.ToInt32(minRoomCount.Value);
                                int maxRoomCountValue = Convert.ToInt32(maxRoomCount.Value);
                                if (maxRoomCountValue >= minRoomCountValue)
                                {
                                    string disctrictValue = districtBox.Text.ToString();
                                    string homeTypeValue = homeTypeBox.Text.ToString();

                                    string listedItemIdTxt = "";

                                    if (salesCheckbox.Checked)
                                    {
                                        HouseForSale[] saleItems = getSaleItems();
                                        foreach (HouseForSale item in saleItems)
                                        {
                                            if (item.GetSalesPrice() >= minPriceValue && item.GetSalesPrice() <= maxPriceValue)
                                            {
                                                if (item.GetRoomCount() >= minRoomCountValue && item.GetRoomCount() <= maxRoomCountValue)
                                                {
                                                    if (item.GetArea() >= minAreaValue && item.GetArea() <= maxAreaValue)
                                                    {
                                                        if ((districtBox.SelectedIndex >= 0 ? item.GetDistrict() == disctrictValue : true) &&
                                                            (homeTypeBox.SelectedIndex >= 0 ? Enum.GetName(typeof(HomeType), item.GetHomeType()) == homeTypeValue : true))
                                                        {
                                                            if (statusCheckbox.Checked)
                                                            {
                                                                if (item.GetIsActive())
                                                                {
                                                                    itemList.Items.Add(item.HomeDetails());
                                                                    listedItemIdTxt += item.GetRealestateNO().ToString() + "-";
                                                                }
                                                            }
                                                            else
                                                            {
                                                                itemList.Items.Add(item.HomeDetails());
                                                                listedItemIdTxt += item.GetRealestateNO().ToString() + "-";
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }

                                    if (rentCheckbox.Checked)
                                    {
                                        HouseForRent[] rentItems = getRentItems();
                                        foreach (HouseForRent item in rentItems)
                                        {
                                            if (item.GetRentalPrice() >= minPriceValue && item.GetRentalPrice() <= maxPriceValue)
                                            {
                                                if (item.GetRoomCount() >= minRoomCountValue && item.GetRoomCount() <= maxRoomCountValue)
                                                {
                                                    if (item.GetArea() >= minAreaValue && item.GetArea() <= maxAreaValue)
                                                    {
                                                        if ((districtBox.SelectedIndex >= 0 ? item.GetDistrict() == disctrictValue : true) &&
                                                          (homeTypeBox.SelectedIndex >= 0 ? Enum.GetName(typeof(HomeType), item.GetHomeType()) == homeTypeValue : true))
                                                        {
                                                            if (statusCheckbox.Checked)
                                                            {
                                                                if (item.GetIsActive())
                                                                {
                                                                    itemList.Items.Add(item.HomeDetails());
                                                                    listedItemIdTxt += item.GetRealestateNO().ToString() + "-";
                                                                }
                                                            }
                                                            else
                                                            {
                                                                itemList.Items.Add(item.HomeDetails());
                                                                listedItemIdTxt += item.GetRealestateNO().ToString() + "-";
                                                            }

                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }


                                    string[] ids = listedItemIdTxt.Split("-");
                                    int i = 0;
                                    listedItemList = new int[ids.Length];
                                    foreach (string itemId in ids)
                                    {
                                        if (itemId.Length > 0)
                                        {
                                            listedItemList[i] = Convert.ToInt32(itemId.ToString());
                                            i++;
                                        }

                                    }


                                }
                                else { MessageBox.Show("Oda Sayısı Aralığı Düzgün Değil"); }

                            }
                            else { MessageBox.Show("Alan Aralığı Düzgün Değil"); }

                        }
                        else { MessageBox.Show("Alan İçin Bir Sayı Girmelisiniz"); }

                    }
                    else { MessageBox.Show("Fiyat Aralığı Düzgün Değil"); }

                }
                else { MessageBox.Show("Fiyat İçin Bir Sayı Girmelisiniz"); }

            }
            else { MessageBox.Show("Bir İlan Türü Seçmelisiniz"); }

        }

        private void loadDatas()
        {
            HouseForSale[] saleItems = getSaleItems();
            HouseForRent[] rentItems = getRentItems();

            int maxPriceValue = 0;
            int minPriceValue = 0;

            int maxAreaValue = 0;
            int minAreaValue = 0;

            int maxRoomCountValue = 0;
            int minRoomCountValue = 0;

            foreach (HouseForSale item in saleItems)
            {
                if (item.GetSalesPrice() > maxPriceValue)
                {
                    maxPriceValue = item.GetSalesPrice();
                }
                if (item.GetSalesPrice() < minPriceValue)
                {
                    minPriceValue = item.GetSalesPrice();
                }

                if (item.GetArea() > maxAreaValue)
                {
                    maxAreaValue = item.GetArea();
                }
                if (item.GetArea() < minAreaValue)
                {
                    minAreaValue = item.GetArea();
                }

                if (item.GetRoomCount() > maxRoomCountValue)
                {
                    maxRoomCountValue = item.GetRoomCount();
                }
                if (item.GetRoomCount() < minRoomCountValue)
                {
                    minRoomCountValue = item.GetRoomCount();
                }

            }

            foreach (HouseForRent item in rentItems)
            {
                if (item.GetRentalPrice() > maxPriceValue)
                {
                    maxPriceValue = item.GetRentalPrice();
                }
                if (item.GetRentalPrice() < minPriceValue)
                {
                    minPriceValue = item.GetRentalPrice();
                }

                if (item.GetArea() > maxAreaValue)
                {
                    maxAreaValue = item.GetArea();
                }
                if (item.GetArea() < minAreaValue)
                {
                    minAreaValue = item.GetArea();
                }

                if (item.GetRoomCount() > maxRoomCountValue)
                {
                    maxRoomCountValue = item.GetRoomCount();
                }
                if (item.GetRoomCount() < minRoomCountValue)
                {
                    minRoomCountValue = item.GetRoomCount();
                }

            }


            minRoomCount.Minimum = minRoomCountValue;
            minRoomCount.Value = minRoomCountValue;
            maxRoomCount.Maximum = maxRoomCountValue;
            maxRoomCount.Value = maxRoomCountValue;

            maxPrice.Text = maxPriceValue.ToString();
            minPrice.Text = minPriceValue.ToString();

            maxArea.Text = maxAreaValue.ToString();
            minArea.Text = minAreaValue.ToString();

        }

        private static HouseForSale[] getSaleItems()
        {
            string projectDirectory = Directory.GetParent(Environment.CurrentDirectory).Parent.Parent.FullName;
            string[] readLine = File.ReadAllLines(projectDirectory + "\\satilik.txt");

            HouseForSale[] hs = new HouseForSale[0];

            if (readLine.Length > 0)
            {
                hs = new HouseForSale[readLine.Length];
                int i = 0;
                foreach (var item in readLine)
                {
                    int realEstateNO = Convert.ToInt32(item.Split("//")[0].Trim());
                    string[] values = item.Split("//")[1].Split("--");
                    int _roomCount = Convert.ToInt32(values[1]);
                    int _floorNO = Convert.ToInt32(values[2]);
                    int _area = Convert.ToInt32(values[3]);
                    string _district = values[4].Trim();
                    bool isActive = Convert.ToBoolean(values[5].Trim());
                    string _homeType = values[6].Trim();
                    DateTime _buildTime = DateTime.Parse(values[7].Trim());
                    int _salesPrice = Convert.ToInt32(values[8]);

                    HouseForSale h = new HouseForSale(_roomCount, _floorNO, _area, _district, _homeType, _buildTime, _salesPrice);
                    h.SetRealestateNO(realEstateNO);
                    h.SetIsActive(isActive);

                    hs[i] = h;
                    i++;

                }
            }


            return hs;
        }

        private static HouseForRent[] getRentItems()
        {
            string projectDirectory = Directory.GetParent(Environment.CurrentDirectory).Parent.Parent.FullName;
            string[] readLine = File.ReadAllLines(projectDirectory + "\\kiralik.txt");

            HouseForRent[] hr = new HouseForRent[0];

            if (readLine.Length > 0)
            {
                hr = new HouseForRent[readLine.Length];
                int i = 0;
                foreach (var item in readLine)
                {
                    int realEstateNO = Convert.ToInt32(item.Split("//")[0].Trim());
                    string[] values = item.Split("//")[1].Split("--");
                    int _roomCount = Convert.ToInt32(values[1]);
                    int _floorNO = Convert.ToInt32(values[2]);
                    int _area = Convert.ToInt32(values[3]);
                    string _district = values[4].Trim();
                    bool isActive = Convert.ToBoolean(values[5].Trim());
                    string _homeType = values[6];
                    DateTime _buildTime = DateTime.Parse(values[7].Trim());
                    int _deposit = Convert.ToInt32(values[8]);
                    int _rentPrice = Convert.ToInt32(values[9]);

                    HouseForRent r = new HouseForRent(_roomCount, _floorNO, _area, _district, _homeType, _buildTime, _deposit, _rentPrice);
                    r.SetRealestateNO(realEstateNO);
                    r.SetIsActive(isActive);

                    hr[i] = r;
                    i++;
                }
            }

            return hr;

        }

        private bool checkNumber(string text)
        {
            bool isCheck = true;

            foreach (char c in text)
            {
                if (c >= '0' && c <= '9')
                {
                    isCheck = true;
                }
                else
                {
                    isCheck = false;
                    break;
                }
            }

            return isCheck;
        }

        private void loadDistrict()
        {
            string projectDirectory = Directory.GetParent(Environment.CurrentDirectory).Parent.Parent.FullName;
            string[] readLine = File.ReadAllLines(projectDirectory + "\\districts.txt");

            foreach (var item in readLine)
            {
                districtBox.Items.Add(item);
            }

        }

        private void loadHomeType()
        {
            foreach (var item in Enum.GetNames(typeof(HomeType)))
            {
                homeTypeBox.Items.Add(item.ToString());
            }
        }

        public static void LoadHouses()
        {
            H = new House[1000];
            HouseForSale[] saleItems = getSaleItems();
            HouseForRent[] rentItems = getRentItems();
            foreach (var item in saleItems)
            {
                H[HID] = (House)item;
                HID++;
            }
            foreach (var item in rentItems)
            {
                H[HID] = (House)item;
                HID++;
            }
        }

        private void clearBtn_Click(object sender, EventArgs e)
        {
            itemList.Items.Clear();
            loadDatas();
            districtBox.SelectedIndex = -1;
            homeTypeBox.SelectedIndex = -1;
            editBtn.Enabled = false;
            statusCheckbox.Checked = true;
            salesCheckbox.Checked = true;
            rentCheckbox.Checked = true;
        }

        private void statusCheckbox_CheckedChanged(object sender, EventArgs e)
        {
            if (statusCheckbox.Checked)
            {
                statusCheckbox.Text = "Aktif Olanlar";
            }
            else
            {
                statusCheckbox.Text = "Hepsi";
            }
        }

        private void salesCheckbox_CheckedChanged(object sender, EventArgs e)
        {
            if (!salesCheckbox.Checked)
            {
                if (!rentCheckbox.Checked)
                {
                    rentCheckbox.Checked = true;
                }
            }
        }

        private void rentCheckbox_CheckedChanged(object sender, EventArgs e)
        {
            if (!rentCheckbox.Checked)
            {
                if (!salesCheckbox.Checked)
                {
                    salesCheckbox.Checked = true;
                }
            }
        }

        private void itemList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (itemList.SelectedIndex >= 0)
            {
                int houseId = listedItemList[itemList.SelectedIndex];
                foreach (House item in H)
                {
                    if (item != null)
                    {
                        if (item.GetRealestateNO() == houseId)
                        {
                            if (item is HouseForRent)
                            {
                                selectedItem = item;
                                editBtn.Enabled = true;
                            }
                            else
                            {
                                selectedItem = item;
                                editBtn.Enabled = true;
                            }
                        }
                    }

                }
            }
            else
            {
                editBtn.Enabled = false;
            }
        }

        private void editBtn_Click(object sender, EventArgs e)
        {
            Update edit = new Update();
            edit.Show();
        }
    }
}
