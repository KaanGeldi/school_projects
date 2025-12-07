using HouseClasses;
using HouseForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HouseForms
{
    public partial class Update : Form
    {
        public House item;
        public Update()
        {
            InitializeComponent();
        }

        private void Update_Load(object sender, EventArgs e)
        {
            loadDistrict();
            loadHomeType();

            item = Query.selectedItem;
            roomCount.Value = item.GetRoomCount();
            floorNOTextbox.Text = item.GetFloorNO().ToString();
            areaTextbox.Text = item.GetArea().ToString();
            districtBox.SelectedIndex = districtBox.Items.IndexOf(item.GetDistrict());
            homeTypebox.SelectedIndex = homeTypebox.Items.IndexOf(Enum.GetName(typeof(HomeType), item.GetHomeType()));
            statucCheckbox.Checked = item.GetIsActive();
            buildDateBox.Value = item.GetBuildDate();

            if (item is HouseForRent)
            {
                rentCheckbox.Checked = true;
                rentGroup.Enabled = true;
                saleGroup.Enabled = false;

                depositPrice.Text = ((HouseForRent)item).GetDeposit().ToString();
                rentPrice.Text = ((HouseForRent)item).GetRentalPrice().ToString();
            }
            else
            {
                saleCheckbox.Checked = true;
                saleGroup.Enabled = true;
                rentGroup.Enabled = false;

                salesPrice.Text = ((HouseForSale)item).GetSalesPrice().ToString();
            }
        }

        private void saveBtn_Click(object sender, EventArgs e)
        {
            if (checkNumber(floorNOTextbox.Text) && Convert.ToInt32(floorNOTextbox.Text) != item.GetFloorNO())
            {
                item.SetFloorNO(Convert.ToInt32(floorNOTextbox.Text));
            }
            if (checkNumber(areaTextbox.Text) && Convert.ToInt32(areaTextbox.Text) != item.GetArea())
            {
                item.SetArea(Convert.ToInt32(areaTextbox.Text));
            }
            if (Convert.ToInt32(roomCount.Value) != item.GetRoomCount())
            {
                item.SetRoomCount(Convert.ToInt32(roomCount.Value));
            }
            if (statucCheckbox.Checked != item.GetIsActive())
            {
                item.SetIsActive(statucCheckbox.Checked);
            }

            if (saleCheckbox.Checked && item is HouseForSale)
            {
                HouseForSale s = (HouseForSale)item;
                string projectDirectory = Directory.GetParent(Environment.CurrentDirectory).Parent.Parent.FullName;
                string[] readLine = File.ReadAllLines(projectDirectory + "\\satilik.txt");

                string salesTxt = "";
                foreach (string houseSale in readLine)
                {
                    int houseSaleID = Convert.ToInt32(houseSale.Split("//")[0].Trim());
                    if (houseSaleID == item.GetRealestateNO())
                    {
                        string updateSale = string.Format("{0} // sale -- {1} -- {2} -- {3} -- {4} -- {5} -- {6} -- {7:D} -- {8} ",
                        item.GetRealestateNO(), item.GetRoomCount(), item.GetFloorNO(), item.GetArea(), item.GetDistrict(),
                        item.GetIsActive(), item.GetHomeType(), item.GetBuildDate(), ((HouseForSale)item).GetSalesPrice());

                        salesTxt += updateSale + "\n";

                    }
                    else
                    {
                        salesTxt += houseSale + "\n";
                    }
                }

                File.WriteAllText(projectDirectory + "\\satilik.txt", salesTxt);
            }
            else if (rentCheckbox.Checked && item is HouseForRent)
            {
                HouseForRent s = (HouseForRent)item;
                string projectDirectory = Directory.GetParent(Environment.CurrentDirectory).Parent.Parent.FullName;
                string[] readLine = File.ReadAllLines(projectDirectory + "\\kiralik.txt");

                string rentsTxt = "";
                foreach (string houseSale in readLine)
                {
                    int houseSaleID = Convert.ToInt32(houseSale.Split("//")[0].Trim());
                    if (houseSaleID == item.GetRealestateNO())
                    {
                        string updateRent = string.Format("{0} // rent -- {1} -- {2} -- {3} -- {4} -- {5} -- {6} -- {7:D} -- {8} -- {9} ",
                    item.GetRealestateNO(), item.GetRoomCount(), item.GetFloorNO(), item.GetArea(), item.GetDistrict(),
                    item.GetIsActive(), item.GetHomeType(), item.GetBuildDate(), ((HouseForRent)item).GetDeposit(), ((HouseForRent)item).GetRentalPrice());

                        rentsTxt += updateRent + "\n";
                    }
                    else
                    {
                        rentsTxt += houseSale + "\n";
                    }
                }

                File.WriteAllText(projectDirectory + "\\kiralik.txt", rentsTxt);
            }
            else
            {
                if (item is HouseForSale && rentCheckbox.Checked)
                {
                    if (checkNumber(depositPrice.Text.ToString()))
                    {
                        if (checkNumber(rentPrice.Text.ToString()))
                        {
                            deleteItem(item.GetRealestateNO(), false);
                            convertItem(item, true);
                        }
                        else { MessageBox.Show("Kira Ücreti Sadece Sayı Olabilir"); }

                    }
                    else { MessageBox.Show("Depozito Sadece Sayı Olabilir"); }
                }
                else if (item is HouseForRent && saleCheckbox.Checked)
                {
                    if (checkNumber(salesPrice.Text.ToString()))
                    {
                        deleteItem(item.GetRealestateNO(), true);
                        convertItem(item, false);
                    }
                    else { MessageBox.Show("Satış Fiyatı Sadece Sayı Olabilir"); }
                }
            }

            Query.LoadHouses();
            this.Close();
        }



        private void deleteItem(int itemID, bool isRent)
        {
            if (isRent)
            {
                HouseForRent s = (HouseForRent)item;
                string projectDirectory = Directory.GetParent(Environment.CurrentDirectory).Parent.Parent.FullName;
                string[] readLine = File.ReadAllLines(projectDirectory + "\\kiralik.txt");

                string rentsTxt = "";
                foreach (string houseSale in readLine)
                {
                    int houseSaleID = Convert.ToInt32(houseSale.Split("//")[0].Trim());
                    if (houseSaleID != itemID)
                    {
                        rentsTxt += houseSale + "\n";
                    }
                }

                File.WriteAllText(projectDirectory + "\\kiralik.txt", rentsTxt);
            }
            else
            {
                HouseForSale s = (HouseForSale)item;
                string projectDirectory = Directory.GetParent(Environment.CurrentDirectory).Parent.Parent.FullName;
                string[] readLine = File.ReadAllLines(projectDirectory + "\\satilik.txt");

                string salesTxt = "";
                foreach (string houseSale in readLine)
                {
                    int houseSaleID = Convert.ToInt32(houseSale.Split("//")[0].Trim());
                    if (houseSaleID != itemID)
                    {
                        salesTxt += houseSale + "\n";
                    }
                }

                File.WriteAllText(projectDirectory + "\\satilik.txt", salesTxt);
            }

        }
        private void convertItem(House h, bool isRent)
        {
            if (isRent)
            {
                int depositValue = Convert.ToInt32(depositPrice.Text.ToString());
                int rentPriceValue = Convert.ToInt32(rentPrice.Text.ToString());
                HouseForRent r = new HouseForRent(h.GetRoomCount(), h.GetFloorNO(), h.GetArea(),
                    h.GetDistrict(), Enum.GetName(typeof(HomeType), h.GetHomeType()), h.GetBuildDate(), depositValue, rentPriceValue);

                string projectDirectory = Directory.GetParent(Environment.CurrentDirectory).Parent.Parent.FullName;
                string[] readLine = File.ReadAllLines(projectDirectory + "\\kiralik.txt");

                string rentsTxt = "";
                foreach (var item in readLine)
                {
                    rentsTxt += item + "\n";
                }

                string newRent = string.Format("{0} // rent -- {1} -- {2} -- {3} -- {4} -- {5} -- {6} -- {7:D} -- {8} -- {9} ",
                    r.GetRealestateNO(), r.GetRoomCount(), r.GetFloorNO(), r.GetArea(), r.GetDistrict(),
                    r.GetIsActive(), r.GetHomeType(), r.GetBuildDate(), r.GetDeposit(), r.GetRentalPrice());
                rentsTxt += newRent;

                File.WriteAllText(projectDirectory + "\\kiralik.txt", rentsTxt);

            }
            else
            {
                int salePriceValue = Convert.ToInt32(salesPrice.Text.ToString());
                HouseForSale s = new HouseForSale(h.GetRoomCount(), h.GetFloorNO(), h.GetArea(),
                    h.GetDistrict(), Enum.GetName(typeof(HomeType), h.GetHomeType()), h.GetBuildDate(), salePriceValue);
                string projectDirectory = Directory.GetParent(Environment.CurrentDirectory).Parent.Parent.FullName;
                string[] readLine = File.ReadAllLines(projectDirectory + "\\satilik.txt");

                string salesTxt = "";
                foreach (var item in readLine)
                {
                    salesTxt += item + "\n";
                }

                string newSale = string.Format("{0} // sale -- {1} -- {2} -- {3} -- {4} -- {5} -- {6} -- {7:D} -- {8} ",
                    s.GetRealestateNO(), s.GetRoomCount(), s.GetFloorNO(), s.GetArea(), s.GetDistrict(),
                    s.GetIsActive(), s.GetHomeType(), s.GetBuildDate(), s.GetSalesPrice());
                salesTxt += newSale;

                File.WriteAllText(projectDirectory + "\\satilik.txt", salesTxt);

            }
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
                homeTypebox.Items.Add(item.ToString());
            }
        }
        private void saleCheckbox_CheckedChanged(object sender, EventArgs e)
        {
            if (saleCheckbox.Checked)
            {
                saleGroup.Enabled = true;
            }
            else
            {
                saleGroup.Enabled = false;
            }
        }

        private void rentCheckbox_CheckedChanged(object sender, EventArgs e)
        {

            if (rentCheckbox.Checked)
            {
                rentGroup.Enabled = true;
            }
            else
            {
                rentGroup.Enabled = false;
            }
        }

        private void statucCheckbox_CheckedChanged(object sender, EventArgs e)
        {
            if (statucCheckbox.Checked)
            {
                statucCheckbox.Text = "Aktif";
            }
            else
            {
                statucCheckbox.Text = "Pasif";
            }
        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {
            if(item is HouseForRent)
            {
                deleteItem(item.GetRealestateNO(), true);
            }
            else
            {
                deleteItem(item.GetRealestateNO(), false);
            }
            this.Close();
        }
    }
}
