using Microsoft.VisualBasic.ApplicationServices;
using System.Xml.Linq;

namespace tlotdREMAKEEEEEEE
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            //ez itt shop
            btnStartGame.Click += ButtonActionTitle;
            this.Load += TitleScreen;
            this.Load += Loadin;
            btnShop.Click += ButtonShopNormal;
            lbShop.SelectedIndexChanged += ShoppingChoosing;
            btnShop_Accept.Click += ShopAccept;
            btnBcaktoTown.Click += Vissztown;
            btnIzsakhatizsak.Click += Displayhatizsak;
            btnHatizsakClose.Click += Eltuntethatizsak;
            btnjovana.Click += EltuntetTextbox;
            lblHp.Text = $"Hp: {hp}";
            lblmoni.Text = $"Pénz: {penz}$";
            btnShop_Sale.Click += Quiza;
            btnValasz.Click += QuizValasz;
            btnjovana.Click += EltuntetTextbox;
            btnnebox.Click += EltuntetTextbox;
            btnjodiscount.Click += Shopclear;
            //shop vege

            //idk man
            lbhatizsak.SelectedIndexChanged += Inventory;
            //aaaaaa

            //ez meg cave
            btnCave.Click += ButtonCave;
            btnharc.Click += Fight;
            btnhaggyabeken.Click += Elfutás;
            //cave vege
        }
        private List<Items> itemslist;
        private List<Quiz> quizlist;
        private List<Mobok> moblist;
        private List<Mobok> defeat = new List<Mobok>();
        private bool slimedefeat = false;
        private bool skeletondefeat = false;
        private bool goblindefeat = false;
        private bool paokdefeat = false;
        private bool barnanedefeat = false;
        private int mobhealth;
        private int damage = 5;
        private int level = 0;
        private int xp = 0;
        private int penz = 2000;
        private int hp = 100;
        private List<Items> izsakhatizsak;
        private int randomszam;

        public void TitleScreen(object sender, EventArgs e)
        {
            pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.title;
            btnStartGame.Visible = true;
            btnIzsakhatizsak.Visible = false;
        }

        public void ButtonActionTitle(object sender, EventArgs e)
        {
            //jatekmegnyitasa
            btnStartGame.Visible = false;
            pbMain.Image = null;
            pbMain.Invalidate();
            pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.town;
            btnCave.Visible = true;
            btnShop.Visible = true;
            btnIzsakhatizsak.Visible = true;
            btnHatizsakClose.Visible = true;
            lblHp.Visible = true;
            lblmoni.Visible = true;
            izsakhatizsak = new List<Items>
            {
                new Items(0, "Cigányverő", 0, 5, 0),
            };
        }

        public void Loadin(object sender, EventArgs e)
        {
            //adatok felnyomasa mge leterehozasa
            izsakhatizsak = new List<Items>
            {
                new Items(0, "Cigányverő", 0, 5, 0),
            };
            lbhatizsak.Items.Add(izsakhatizsak[0].Name);
            //shop
            itemslist = new List<Items>
            {
                new Items(1, "Ironkard", 2000, 10, 0),
                new Items(2, "Diakard", 4000, 20, 0),
                new Items(3, "????", 10000, 100, 0),
                new Items(4, "krumpli (30hpt ad)", 1000, 0, 30),
                new Items(5, "kenyér (60hpt ad)", 3000, 0, 60)
            };

            for(int i = 0; i < itemslist.Count - 3; i++)
            {
                lbShop.Items.Add($"{itemslist[i].Name} - Ár: {itemslist[i].Price} - Sebzés: {itemslist[i].Damage}");
            }

            for(int i = 2; i < itemslist.Count; i++)
            {
                lbShop.Items.Add($"{itemslist[i].Name} - Ár: {itemslist[i].Price}");
            }

            moblist = new List<Mobok>
            {
                //name, health, damage, penzamitadhamegolod, lvl, xpittvanmar
                new Mobok("Slime", 20, 5, 300, 0, 50),
                new Mobok("Skeleton", 40, 10, 400, 1, 60),
                new Mobok("Goblin", 50, 15, 500, 3, 70),
                new Mobok("Pók", 80, 20, 700, 4, 80),
                new Mobok("Sárkány", 1000, 30, 10000, 6, 100),
            };
        }

        public void ButtonShopNormal(object sender, EventArgs e)
        {
            //shop megnyit
            btnIzsakhatizsak.Visible = true;
            pbMain.Image = null;
            pbMain.Invalidate();
            btnShop.Visible = false;
            btnCave.Visible = false;
            pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.borosshop;
            lbShop.Visible = true;
            btnShop_Accept.Visible = true;
            btnShop_Sale.Visible = true;
            btnBcaktoTown.Visible = true;
            btnHatizsakClose.Visible = true;
            lblHp.Visible = true;
            lblmoni.Visible = true;
        }

        public void ShoppingChoosing(object sender, EventArgs e)
        {
            //shopinpg
            switch (lbShop.Items.IndexOf(lbShop.SelectedItem))
            {
                case 0:
                    pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.ironkard;
                    lblHp.Text = $"Hp: {hp}";
                    break;
                case 1:
                    pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.gyemantkard;
                    lblHp.Text = $"Hp: {hp}";
                    break;
                case 2:
                    pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.abszolutmpkard;
                    lblHp.Text = $"Hp: {hp}";
                    break;
                case 3:
                    pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.rovidhealingpoti;
                    lblHp.Text = $"Hp: {hp} + {itemslist[3].Heal}";
                    break;
                case 4:
                    pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.hoszuhealing;
                    lblHp.Text = $"Hp: {hp} + {itemslist[4].Heal}";
                    break;
                default:
                    lblHp.Text = $"Hp: {hp}";
                    break;
            }
        }

        public void ShopAccept(object sender, EventArgs e)
        {
            if(lbShop.SelectedItem == null)
            {
                MessageBox.Show("a semmit ne akard már megvenni haver");
                return;
            }
            //shopinpg
            switch (lbShop.Items.IndexOf(lbShop.SelectedItem))
            {
                case 0:
                    foreach (var i in izsakhatizsak)
                    {
                        if(i == itemslist[0])
                        {
                            tbMondvalamit.Visible = true;
                            btnjovana.Visible = true;
                            tbMondvalamit.Text = "ilyened már van";
                            pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.borosshop;
                            return;
                        }
                    }
                    if (penz >= itemslist[0].Price)
                    {
                        izsakhatizsak.Add(itemslist[0]);
                        lbhatizsak.Items.Add(itemslist[0].Name);
                        penz -= itemslist[0].Price;
                        lblmoni.Text = $"Pénz: {penz}$";
                        damage = itemslist[0].Damage;
                    }
                    else
                    {
                        tbMondvalamit.Visible = true;
                        btnjovana.Visible = true;
                        tbMondvalamit.Text = "Csoro vagy";
                        pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.borosshop;
                    }
                    break;
                case 1:
                    foreach (var i in izsakhatizsak)
                    {
                        if (i == itemslist[1])
                        {
                            tbMondvalamit.Visible = true;
                            btnjovana.Visible = true;
                            tbMondvalamit.Text = "ilyened már van";
                            pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.borosshop;
                            return;
                        }
                    }
                    if (penz >= itemslist[1].Price)
                    {
                        izsakhatizsak.Add(itemslist[1]);
                        lbhatizsak.Items.Add(itemslist[1].Name);
                        penz -= itemslist[1].Price;
                        lblmoni.Text = $"Pénz: {penz}$";
                        damage = itemslist[1].Damage;
                    }
                    else
                    {
                        tbMondvalamit.Visible = true;
                        btnjovana.Visible = true;
                        tbMondvalamit.Text = "Csoro vagy";
                        pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.borosshop;
                    }
                    break;
                case 2:
                    foreach (var i in izsakhatizsak)
                    {
                        if (i == itemslist[2])
                        {
                            tbMondvalamit.Visible = true;
                            btnjovana.Visible = true;
                            tbMondvalamit.Text = "ilyened már van";
                            pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.borosshop;
                            return;
                        }
                    }
                    if (penz >= itemslist[2].Price)
                    {
                        izsakhatizsak.Add(itemslist[2]);
                        lbhatizsak.Items.Add(itemslist[2].Name);
                        penz -= itemslist[2].Price;
                        lblmoni.Text = $"Pénz: {penz}$";
                        damage = itemslist[2].Damage;
                    }
                    else
                    {
                        tbMondvalamit.Visible = true;
                        btnjovana.Visible = true;
                        tbMondvalamit.Text = "Csoro vagy";
                        pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.borosshop;
                    }
                    break;
                case 3:
                    if (penz >= itemslist[0].Price && hp < 100)
                    {
                        hp += itemslist[3].Heal;
                        penz -= itemslist[0].Price;
                        lblmoni.Text = $"Pénz: {penz}$";
                    }
                    else if (hp == 100)
                    {
                        tbMondvalamit.Visible = true;
                        btnnebox.Visible = true;
                        tbMondvalamit.Text = "Full hpd van ember";
                        btnnebox.Text = "Jo ne verj meg pls";
                        pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.borosshop;
                    }
                    else
                    {
                        tbMondvalamit.Visible = true;
                        btnjovana.Visible = true;
                        tbMondvalamit.Text = "Csoro vagy";
                        pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.borosshop;
                    }
                    break;
                case 4:
                    if (penz >= itemslist[0].Price && hp < 100)
                    {
                        hp += itemslist[3].Heal;
                        penz -= itemslist[0].Price;
                        lblmoni.Text = $"Pénz: {penz}$";
                    }
                    else if (hp == 100)
                    {
                        tbMondvalamit.Visible = true;
                        btnnebox.Visible = true;
                        tbMondvalamit.Text = "Full hpd van ember";
                        btnnebox.Text = "Jo ne verj meg pls";
                        pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.borosshop;
                    }
                    else
                    {
                        tbMondvalamit.Visible = true;
                        btnjovana.Visible = true;
                        tbMondvalamit.Text = "Csoro vagy";
                        pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.borosshop;
                    }
                    break;
                default:
                    break;
            }
        }
        public void Vissztown(object sender, EventArgs e)
        {
            //ah shi here we go again
            btnIzsakhatizsak.Visible = true;
            pbMain.Image = null;
            pbMain.Invalidate();
            pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.town;
            btnCave.Visible = true;
            btnShop.Visible = true;
            lbShop.Visible = false;
            btnShop_Accept.Visible = false;
            btnShop_Sale.Visible = false;
            btnBcaktoTown.Visible = false;
            btnHatizsakClose.Visible = true;
            lblHp.Visible = true;
            lblHp.Text = $"Hp: {hp}";
        }

        public void Displayhatizsak(object sender, EventArgs e)
        {
            lbhatizsak.Visible = true;
        }
        public void Eltuntethatizsak(object sender, EventArgs e)
        {
            lbhatizsak.Visible = false;
            tbinvenroty.Visible = false;
            pbinventory.Visible = false;
            lbljelenlegidamage.Visible = false;
        }
        public void EltuntetTextbox(object sender, EventArgs e)
        {
            tbMondvalamit.Visible = false;
            btnjovana.Visible = false;
            tbMondvalamit.Text = "";
            tbValasz.Text = "";
            tbValasz.BackColor = Color.White;
            tbValasz.Visible = false;
            btnValasz.Visible = false;
            btnnebox.Visible = false;
        }

        public void Quiza(object sender, EventArgs e)
        {
            quizlist = new List<Quiz>
            {
                new Quiz(0, "Mennyi 2+2?", "4", "Szuper", "AZZ komoly", 100),
                new Quiz(1, "Milyen betűvel írjuk a fieldeket?", "nagy", "Nagyon jó", "Még mindig nem megy?", 200),
                new Quiz(2, "Melyik a legjobb programozási nyelv?", "c#", "Helyes", "Végülis valid opinion", 100),
                new Quiz(3, "Ki a goat?", "maga", ":)", ":(", 500),
                new Quiz(4, "Mennyi 5-3?", "2", "Szuper", "AZZ komoly", 10),
                new Quiz(5, "Melyik gombbal megyünk a kód-behind nézetbe?", "f7", "Na ammár valami", ">:(", 20),
                new Quiz(6, "Hogy hívják a nemoban a narancs-fehér csikos kishalat?", "nemo", "Aztaaa", "Guy", 20),
                new Quiz(7, "Mi drenko fursonája?", "oroszlán", "amúgy hellnaw", "inkább ne is akard tudni", 50),
                new Quiz(8, "Milyen szinü az olasz zászló?", "zöldfehérpiros", "Gratulálok elvtárs", "Irány a gulag öcsi", 20),
            };

            Random rnd = new Random();
            randomszam = rnd.Next(0, quizlist.Count);

            tbMondvalamit.Visible = true;
            tbMondvalamit.Text = quizlist[randomszam].Kvescson;

            tbValasz.Visible = true;
            tbValasz.Clear();

            btnValasz.Visible = true;
            btnjovana.Visible = true;
            tbTip.Visible = true;
        }

        public void Shopclear(object sender, EventArgs e)
        {
            lbShop.Items.Clear();
            for (int i = 0; i < itemslist.Count - 3; i++)
            {
                lbShop.Items.Add($"{itemslist[i].Name} - Ár: {itemslist[i].Price} - Sebzés: {itemslist[i].Damage}");
            }

            for (int i = 2; i < itemslist.Count; i++)
            {
                lbShop.Items.Add($"{itemslist[i].Name} - Ár: {itemslist[i].Price}");
            }
            btnjodiscount.Visible = false;
            tbMondvalamit.Visible = false;
            tbTip.Visible = false;
            tbValasz.Visible = false;
            btnjovana.Visible = false;
            btnValasz.Visible = false;
            pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.borosshop;
        }

        public void QuizValasz(object sender, EventArgs e)
        {
            //release me from this hell
            Quiz i = quizlist[randomszam] as Quiz;
            if (tbValasz.Text == i.Kvescsonvalasz)
            {
                tbValasz.BackColor = Color.Green;
                tbMondvalamit.Text = i.Dicseret;
                quizlist.Remove(i);
                for(int x = 0; x < itemslist.Count; x++)
                {
                    itemslist[x].Price -= i.Discountmennyiseg;
                }
                tbTip.Visible = false;
                btnjovana.Visible = false;
                btnjodiscount.Visible = true;
                pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.borostart;
            }
            else
            {
                tbValasz.BackColor = Color.Red;
                tbMondvalamit.Text = i.Lebaszas;
                tbTip.Visible = false;
            }
        }

        public void Inventory(object sender, EventArgs e)
        {
            pbinventory.Visible = true;
            tbinvenroty.Visible = true;
            lbljelenlegidamage.Visible = true;
            switch (lbhatizsak.Items.IndexOf(lbhatizsak.SelectedItem))
            {
                case 0:
                    pbinventory.Image = tlotdREMAKEEEEEEE.Properties.Resources.ciganykard;
                    tbinvenroty.Text = "Cigányverő - Sebzés: 5 \n leakartad adni a méh telepen\n aztán végül el tp-ztek egy random városba\n így nemtudtad leadni";
                    lbljelenlegidamage.Text = $"mostani dmg: {damage}";
                    break;
                case 1:
                    pbinventory.Image = tlotdREMAKEEEEEEE.Properties.Resources.iro;
                    tbinvenroty.Text = $"Ironkard - Sebzés: {itemslist[0].Damage} \n random kukázott cucc \n kicst eszi a rozsda de nembaj hagyjad";
                    lbljelenlegidamage.Text = $"mostani dmg: {damage}";
                    break;
                case 2:
                    pbinventory.Image = tlotdREMAKEEEEEEE.Properties.Resources.gyemnat;
                    tbinvenroty.Text = $"Diakard - Sebzés: {itemslist[1].Damage}\n fuxos kard \n bgyn lennél rég kilopták volna a kezedből";
                    lbljelenlegidamage.Text = $"mostani dmg: {damage}";
                    break;
                case 3:
                    pbinventory.Image = tlotdREMAKEEEEEEE.Properties.Resources.abszolutmagyarpetrű;
                    tbinvenroty.Text = $"???? - Sebzés: {itemslist[2].Damage} \n fullos \n há elv ezzel meglehet verni a sárkányt de idk";
                    lbljelenlegidamage.Text = $"mostani dmg: {damage}";
                    break;
                default:
                    break;
            }
        }

        public void ButtonCave(object sender, EventArgs e)
        {
            //ha it jönek amja mobok vagy valami ja csak display
            btnStartGame.Visible = false;
            pbMain.Image = null;
            pbMain.Invalidate();
            pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.Cave;
            btnBcaktoTown.Visible = true;
            btnIzsakhatizsak.Visible = true;
            btnHatizsakClose.Visible = true;
            lblHp.Visible = true;
            lblmoni.Visible = true;
            btnhaggyabeken.Visible = true;
            btnharc.Visible = true;

            //mobkivalasztas
            if (level == 1 && slimedefeat == false)
            {
                pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.cigány;
                //defeat.Add(moblist[0]);
                //slimedefeat = true;
            }
            else if (level == 3 && skeletondefeat == false)
            {
                pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.csont;
                //defeat.Add(moblist[1]);
                //skeletondefeat = true;
            }
            else if (level == 4 && goblindefeat == false)
            {
                pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.goblinvagymi;
                //defeat.Add(moblist[2]);
                //goblindefeat = true;
            }
            else if (level == 6 && paokdefeat == false)
            {
                pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.paokű;
                //defeat.Add(moblist[3]);
                //paokdefeat = true;
            }
            else if (level == 10 && barnanedefeat == false)
            {
                pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.megleszekverveugyerzem;
                //defeat.Add(moblist[4]);
                //barnanedefeat = true;
            }
            else
            {
                pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.Cave;
            }
        }
        
        public void Fight(object sender, EventArgs e)
        {
            //ez it a sima barlang fight me szopatom magam azt csinaltam traininget is elv de aztán tudja tök majd meglátjuk
            btnhaggyabeken.Visible = true;
            btnharc.Visible = true;

            if (level >= 1 && slimedefeat == false)
            {
                mobhealth = moblist[0].Health;
                mobhealth -= damage;
                hp -= moblist[0].Damage;
                if (mobhealth <= 0 && hp != 0)
                {
                    MessageBox.Show($"Kinyiffantottál egy {moblist[0].Name}-t és {moblist[0].Xpittvanmar} xp-t kaptál meg {moblist[0].Penzamitadhamegolod}$-t");
                    slimedefeat = true;
                    defeat.Add(moblist[0]);
                }
                else if (hp == 0)
                {
                    MessageBox.Show("meghaltál");
                }
            }
            if (level >= 3 && skeletondefeat == false)
            {
                mobhealth = moblist[1].Health;
                mobhealth -= damage;
                hp -= moblist[1].Damage;
                if (mobhealth <= 0 && hp != 0)
                {
                    MessageBox.Show($"Kinyiffantottál egy {moblist[1].Name}-t és {moblist[1].Xpittvanmar} xp-t kaptál meg {moblist[1].Penzamitadhamegolod}$-t");
                    skeletondefeat = true;
                    defeat.Add(moblist[1]);
                }
                else if (hp == 0)
                {
                    MessageBox.Show("meghaltál");
                }
            }
            if (level >= 4 && goblindefeat == false)
            {
                mobhealth = moblist[2].Health;
                mobhealth -= damage;
                hp -= moblist[2].Damage;
                if (mobhealth <= 0 && hp != 0)
                {
                    MessageBox.Show($"Kinyiffantottál egy {moblist[2].Name}-t és {moblist[2].Xpittvanmar} xp-t kaptál meg {moblist[2].Penzamitadhamegolod}$-t");
                    goblindefeat = true;
                    defeat.Add(moblist[2]);
                }
                else if (hp == 0)
                {
                    MessageBox.Show("meghaltál");
                }
            }
            if (level >= 6 && paokdefeat == false)
            {
                mobhealth = moblist[3].Health;
                mobhealth -= damage;
                hp -= moblist[3].Damage;
                if (mobhealth <= 0 && hp != 0)
                {
                    MessageBox.Show($"Kinyiffantottál egy {moblist[3].Name}-t és {moblist[3].Xpittvanmar} xp-t kaptál meg {moblist[3].Penzamitadhamegolod}$-t");
                    paokdefeat = true;
                    defeat.Add(moblist[3]);
                }
                else if (hp == 0)
                {
                    MessageBox.Show("meghaltál");
                }
            }
            if (level >= 10 && barnanedefeat == false)
            {
                mobhealth = moblist[4].Health;
                mobhealth -= damage;
                hp -= moblist[4].Damage;
                if (mobhealth <= 0 && hp!= 0)
                {
                    MessageBox.Show($"Kinyiffantottál egy {moblist[4].Name}-t és {moblist[4].Xpittvanmar} xp-t kaptál meg {moblist[4].Penzamitadhamegolod}$-t");
                    barnanedefeat = true;
                    defeat.Add(moblist[4]);
                }
                else if (hp == 0)
                {
                    MessageBox.Show("meghaltál");
                }
            }
        }

        private void Elfutás(object sender, EventArgs e)
        {
            //jo buzi vagy
            pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.Cave;
            tbMondvalamit.Visible = true;
            tbMondvalamit.Text = "elfuttottál (jo béna vagy)";
            btnBcaktoTown.Visible = true;
            btnharc.Visible = false;
            btnhaggyabeken.Visible = false;
            btnjovana.Visible = true;
        }

        private void Salgotarjan(object sender, EventArgs e)
        {
            //na idefigyu ez majdnem ugyanaz mint a felso de esku h nem ugyanaz
            btnharc.Visible = true;
            btnhaggyabeken.Visible = true;

            if (level >= 1)
            {
                mobhealth = moblist[0].Health;
                mobhealth -= damage;
                if (mobhealth <= 0)
                {
                    MessageBox.Show($"Kinyiffantottál egy {moblist[0].Name}-t és {moblist[0].Xpittvanmar} xp-t kaptál meg {moblist[0].Penzamitadhamegolod}$-t");
                }
            }
            if (level >= 3)
            {
                mobhealth = moblist[1].Health;
                mobhealth -= damage;
                if (mobhealth <= 0)
                {
                    MessageBox.Show($"Kinyiffantottál egy {moblist[1].Name}-t és {moblist[1].Xpittvanmar} xp-t kaptál meg {moblist[1].Penzamitadhamegolod}$-t");
                }
            }
            if (level >= 4)
            {
                mobhealth = moblist[2].Health;
                mobhealth -= damage;
                if (mobhealth <= 0)
                {
                    MessageBox.Show($"Kinyiffantottál egy {moblist[2].Name}-t és {moblist[2].Xpittvanmar} xp-t kaptál meg {moblist[2].Penzamitadhamegolod}$-t");
                }
            }
            if (level >= 6)
            {
                mobhealth = moblist[3].Health;
                mobhealth -= damage;
                if (mobhealth <= 0)
                {
                    MessageBox.Show($"Kinyiffantottál egy {moblist[3].Name}-t és {moblist[3].Xpittvanmar} xp-t kaptál meg {moblist[3].Penzamitadhamegolod}$-t");
                }
            }
            if (level >= 10)
            {
                mobhealth = moblist[4].Health;
                mobhealth -= damage;
                if (mobhealth <= 0)
                {
                    MessageBox.Show($"Kinyiffantottál egy {moblist[4].Name}-t és {moblist[4].Xpittvanmar} xp-t kaptál meg {moblist[4].Penzamitadhamegolod}$-t");
                }
            }
        }
    }
}