using HouseClasses;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;

namespace HouseForms
{
    public partial class Create : Form
    {
        public Create()
        {
            InitializeComponent();
        }


        private void Create_Load(object sender, EventArgs e)
        {
            loadDistrict();
            loadHomeType();
            saleCheckbox.Checked = true;
            rentGroup.Enabled = false;
        }

        // HomeType ve Disctrict kontrol edilmedi
        private void createBtn_Click(object sender, EventArgs e)
        {
            int roomCountValue = Convert.ToInt32(roomCount.Value);
            if (checkNumber(floorNOTextbox.Text.ToString()))
            {
                int floorNoValue = Convert.ToInt32(floorNOTextbox.Text.ToString());
                if(checkNumber(areaTextbox.Text.ToString()))
                {
                    int areaValue = Convert.ToInt32(areaTextbox.Text.ToString());
                    string districtValue = districtBox.Text.ToString();
                    string homeTypeValue = homeTypebox.Text.ToString();
                    DateTime buildTime = buildDateBox.Value;
                    if (saleCheckbox.Checked)
                    {
                        if (checkNumber(salesPrice.Text.ToString()))
                        {
                            int salesPriceValue = Convert.ToInt32(salesPrice.Text.ToString());
                            RealEstateNO.ReadLastRealEstateNO();
                            HouseForSale s = new HouseForSale(roomCountValue, floorNoValue, areaValue, districtValue, homeTypeValue, buildTime,salesPriceValue);
                            writeItemInFile(false, s);
                            rsltText.Text = "İlan Oluşturuldu";
                            rsltText.ForeColor = Color.Green;
                            clearForm();
                        }
                        else{MessageBox.Show("Satış Ücreti Bir Sayı Olmalı");}
                    }
                    else
                    {

                        if (checkNumber(rentPrice.Text.ToString()))
                        {
                            int rentPriceValue = Convert.ToInt32(rentPrice.Text.ToString());
                            if (checkNumber(depositPrice.Text.ToString()))
                            {
                                int depositValue = Convert.ToInt32(depositPrice.Text.ToString());
                                RealEstateNO.ReadLastRealEstateNO();
                                HouseForRent r = new HouseForRent(roomCountValue, floorNoValue, areaValue, districtValue, homeTypeValue, buildTime, depositValue, rentPriceValue);
                                writeItemInFile(true, r);
                                rsltText.Text = "İlan Oluşturuldu";
                                rsltText.ForeColor = Color.Green;
                                clearForm();
                            }
                            else{MessageBox.Show("Depozito Bir Sayı Olmalı");}

                        }
                        else{MessageBox.Show("Kira Ücreti Bir Sayı Olmalı");}

                    }


                }
                else {MessageBox.Show("Ev Alanı bir sayı olmalı");}
            }
            else{MessageBox.Show("Kat Numarası Bir Sayı Olmalı");}

        }



        private void writeItemInFile(bool isRent,House h)
        {
            if (isRent)
            {
                HouseForRent r = (HouseForRent)h;
                string projectDirectory = Directory.GetParent(Environment.CurrentDirectory).Parent.Parent.FullName;
                string[] readLine = File.ReadAllLines(projectDirectory + "\\kiralik.txt");

                string rentsTxt = "";
                foreach(var item in readLine)
                {
                    rentsTxt += item + "\n";
                }

                string newRent = string.Format("{0} // rent -- {1} -- {2} -- {3} -- {4} -- {5} -- {6} -- {7:D} -- {8} -- {9} ",
                    r.GetRealestateNO(), r.GetRoomCount(), r.GetFloorNO(), r.GetArea(), r.GetDistrict(),
                    r.GetIsActive(),r.GetHomeType(),r.GetBuildDate(),r.GetDeposit(),r.GetRentalPrice()); 
                rentsTxt += newRent;

                File.WriteAllText(projectDirectory + "\\kiralik.txt", rentsTxt);

            }
            else
            {
                HouseForSale s = (HouseForSale)h;
                string projectDirectory = Directory.GetParent(Environment.CurrentDirectory).Parent.Parent.FullName;
                string[] readLine = File.ReadAllLines(projectDirectory + "\\satilik.txt");

                string salesTxt = "";
                foreach (var item in readLine)
                {
                    salesTxt += item + "\n";
                }

                string newSale = string.Format("{0} // sale -- {1} -- {2} -- {3} -- {4} -- {5} -- {6} -- {7:D} -- {8} ",
                    s.GetRealestateNO(), s.GetRoomCount(), s.GetFloorNO(), s.GetArea(), s.GetDistrict(),
                    s.GetIsActive(), s.GetHomeType(),  s.GetBuildDate(), s.GetSalesPrice());
                salesTxt += newSale;

                File.WriteAllText(projectDirectory + "\\satilik.txt", salesTxt);

            }

        }


        private void clearForm()
        {
            roomCount.Value = 0;
            floorNOTextbox.Text = "";
            areaTextbox.Text = "";
            districtBox.SelectedIndex = -1;
            homeTypebox.SelectedIndex = -1;
            buildDateBox.Value = buildDateBox.MaxDate;

            saleCheckbox.Checked = true;
            saleGroup.Enabled = true;
            salesPrice.Text = "";

            rentCheckbox.Checked = false;
            rentGroup.Enabled = false;
            rentPrice.Text = "";
            depositPrice.Text = "";

        }

        private bool checkNumber(string text)
        {
            bool isCheck = true;

            foreach(char c in text)
            {
                if(c >=  '0' && c <= '9')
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
    }
}
