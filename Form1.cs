using Microsoft.VisualBasic.ApplicationServices;
using System.Runtime.InteropServices.ObjectiveC;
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
            lbCave.SelectedIndexChanged += BgybuszmegChoose;
            btnHarcmasik.Click += Bgybuszmeg;
            btnTraining.Click += Bgybuszmegloadin;
            btnjovanahaggya.Click += Elfutásgym;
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
        private int mobhealth = 0;
        private int damage = 5;
        private int level = 0;
        private int xp = 0;
        private int penz = 1000;
        private int hp = 100;
        private List<Items> izsakhatizsak;
        private int randomszam;

        public void TitleScreen(object sender, EventArgs e)
        {
            pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.title;
            btnStartGame.Visible = true;
            btnIzsakhatizsak.Visible = false;
            btnHatizsakClose.Visible = false;
            btnCave.Visible = false;
            btnhaggyabeken.Visible = false;
            btnharc.Visible = false;
            btnBcaktoTown.Visible = false;
            lblHp.Visible = false;
            lblmoni.Visible = false;
            lblmobhp.Visible = false;
            lblxp.Visible = false;
            lbllevel.Visible = false;
            hp = 100;
            xp = 0;
            level = 0;
            penz = 1000;
            defeat.Clear();
            slimedefeat = false;
            skeletondefeat = false;
            goblindefeat = false;
            paokdefeat = false;
            barnanedefeat = false;
        }

        public void ButtonActionTitle(object sender, EventArgs e)
        {
            //jatekmegnyitasa
            btnStartGame.Visible = false;
            pbMain.Image = null;
            pbMain.Invalidate();
            pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.town;
            if (level == 0 && slimedefeat == false || level >= 2 && skeletondefeat == false || level >= 4 && goblindefeat == false || level >= 6 && paokdefeat == false || level >= 10 && barnanedefeat == false)
            {
                btnCave.Visible = true;
            }
            btnShop.Visible = true;
            btnIzsakhatizsak.Visible = true;
            btnHatizsakClose.Visible = true;
            lblHp.Visible = true;
            lblmoni.Visible = true;
            izsakhatizsak = new List<Items>
            {
                new Items(0, "Cigányverő", 0, 5, 0),
            };
            lbllevel.Text = $"Level: {level}";
            lblxp.Text = $"Xp: {xp}";
            lblxp.Visible = true;
            lbllevel.Visible = true;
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
                new Mobok("Skeleton", 40, 10, 400, 2, 60),
                new Mobok("Goblin", 50, 15, 500, 4, 70),
                new Mobok("Pók", 80, 20, 700, 6, 80),
                new Mobok("Sárkány", 1000, 30, 10000, 10, 100),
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
                        if (itemslist[0].Price <= 0)
                        {
                            return;
                        }
                        else 
                        {
                            penz -= itemslist[0].Price;
                        }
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
                        if (itemslist[1].Price <= 0)
                        {
                            return;
                        }
                        else
                        {
                            penz -= itemslist[1].Price;
                        }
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
                        if (itemslist[2].Price <= 0)
                        {
                            return;
                        }
                        else
                        {
                            penz -= itemslist[2].Price;
                        }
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
                    if (penz >= itemslist[3].Price && hp < 100)
                    {
                        if (hp + itemslist[3].Heal >= 100)
                        {
                            hp = 100;
                        }
                        else
                        {
                            hp += itemslist[3].Heal;
                        }
                        if (itemslist[3].Price <= 0)
                        {
                            return;
                        }
                        else
                        {
                            penz -= itemslist[3].Price;
                        }
                        lblmoni.Text = $"Pénz: {penz}$";
                        lblHp.Text = $"Hp: {hp}";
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
                    if (penz >= itemslist[4].Price && hp < 100)
                    {
                        if(hp + itemslist[4].Heal >= 100)
                        {
                            hp = 100;
                        }
                        else
                        {
                            hp += itemslist[4].Heal;
                        }
                        if (itemslist[4].Price <= 0)
                        {
                            return;
                        }
                        else
                        {
                            penz -= itemslist[4].Price;
                        }
                        lblmoni.Text = $"Pénz: {penz}$";
                        lblHp.Text = $"Hp: {hp}";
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
            if(level == 0 && slimedefeat == false || level >= 2 && skeletondefeat == false || level >= 4 && goblindefeat == false || level >= 6 && paokdefeat == false || level >= 10 && barnanedefeat == false)
            {
                btnCave.Visible = true;
            }
            btnShop.Visible = true;
            lbShop.Visible = false;
            btnShop_Accept.Visible = false;
            btnShop_Sale.Visible = false;
            btnBcaktoTown.Visible = false;
            btnHatizsakClose.Visible = true;
            lblHp.Visible = true;
            lblHp.Text = $"Hp: {hp}";
            if(slimedefeat == true || skeletondefeat == true || goblindefeat == true || paokdefeat == true || barnanedefeat == true)
            {
                btnTraining.Visible = true;
            }
            btnhaggyabeken.Visible = false;
            btnharc.Visible = false;
            lbCave.Visible = false;
            btnHarcmasik.Visible = false;
            tbMondvalamit.Visible = false;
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
                    if(itemslist[x].Price > 0)
                    {
                        itemslist[x].Price -= i.Discountmennyiseg;
                    }
                    else
                    {
                        itemslist[x].Price = 0;
                    }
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
            btnShop.Visible = false;
            btnCave.Visible = false;
            

            //mobkivalasztas
            if (level >= 0 && slimedefeat == false)
            {
                lblmobhp.Visible = true;
                mobhealth = moblist[0].Health;
                lblmobhp.Text = $"hp: {mobhealth}";
                pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.cigány;
                //defeat.Add(moblist[0]);
                //slimedefeat = true;
            }
            else if (level >= 3 && skeletondefeat == false)
            {
                lblmobhp.Visible = true;
                mobhealth = moblist[1].Health;
                lblmobhp.Text = $"hp: {mobhealth}";
                pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.csont;
                //defeat.Add(moblist[1]);
                //skeletondefeat = true;
            }
            else if (level >= 4 && goblindefeat == false)
            {
                lblmobhp.Visible = true;
                mobhealth = moblist[2].Health;
                lblmobhp.Text = $"hp: {mobhealth}";
                pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.goblinvagymi;
                //defeat.Add(moblist[2]);
                //goblindefeat = true;
            }
            else if (level >= 6 && paokdefeat == false)
            {
                lblmobhp.Visible = true;
                mobhealth = moblist[3].Health;
                lblmobhp.Text = $"hp: {mobhealth}";
                pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.paokű;
                //defeat.Add(moblist[3]);
                //paokdefeat = true;
            }
            else if (level >= 10 && barnanedefeat == false)
            {
                lblmobhp.Visible = true;
                mobhealth = moblist[4].Health;
                lblmobhp.Text = $"hp: {mobhealth}";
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
            lblmobhp.Visible = true;

            if (level >= 0 && slimedefeat == false)
            {
                tbBeszol.Visible = true;
                lblHp.Text = $"Hp: {hp}";
                mobhealth -= damage;
                lblmobhp.Text = $"hp: {mobhealth}";
                tbBeszol.Text = "cigány vagy.";
                hp -= moblist[0].Damage;
                lblHp.Text = $"Hp: {hp}";
                if (hp > 0 && mobhealth <= 0)
                {
                    lblmobhp.Text = $"hp: 0";
                    tbBeszol.Visible = false;
                    lbllevel.Text = $"Level: {level}";
                    lblxp.Text = $"Xp: {xp}";
                    mobhealth = 0;
                    MessageBox.Show($"Kinyiffantottál egy {moblist[0].Name}-t és {moblist[0].Xpittvanmar} xp-t kaptál meg {moblist[0].Penzamitadhamegolod}$-t");
                    slimedefeat = true;
                    defeat.Add(moblist[0]);
                    penz += moblist[0].Penzamitadhamegolod;
                    xp += moblist[0].Xpittvanmar;
                    while (xp >= 1000)
                    {
                        xp -= 1000;
                        level++;
                    }
                    btnhaggyabeken.Visible = false;
                    btnharc.Visible = false;
                    lblmobhp.Visible = false;
                    lblHp.Text = $"Hp: {hp}";
                    lblmoni.Text = $"Pénz: {penz}";
                    pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.Cave;
                }
                else if (hp <= 0)
                {
                    lblHp.Text = $"Hp: {hp}";
                    xp = 0;
                    tbBeszol.Visible = false;
                    MessageBox.Show("meghaltál");
                    this.TitleScreen(sender, e);
                }
            }
            else if (level >= 3 && skeletondefeat == false)
            {
                tbBeszol.Visible = true;
                lbllevel.Text = $"Level: {level}";
                lblxp.Text = $"Xp: {xp}";
                mobhealth -= damage;
                lblHp.Text = $"Hp: {hp}";
                tbBeszol.Text = "olyan csillogás van a szemedbe amilyet a meleg európai pornóban láttam csak egy faszi szemében.";
                lblmobhp.Text = $"hp: {mobhealth}";
                hp -= moblist[1].Damage;
                lblHp.Text = $"Hp: {hp}";
                if (hp > 0 && mobhealth <= 0)
                {
                    lblmobhp.Text = $"hp: 0";
                    tbBeszol.Visible = false;
                    MessageBox.Show($"Kinyiffantottál egy {moblist[1].Name}-t és {moblist[1].Xpittvanmar} xp-t kaptál meg {moblist[1].Penzamitadhamegolod}$-t");
                    skeletondefeat = true;
                    defeat.Add(moblist[1]);
                    mobhealth = 0;
                    penz += moblist[1].Penzamitadhamegolod;
                    xp += moblist[1].Xpittvanmar;
                    while (xp >= 1000)
                    {
                        xp -= 1000;
                        level++;
                    }
                    btnhaggyabeken.Visible = false;
                    btnharc.Visible = false;
                    lblmobhp.Visible = false;
                    lblHp.Text = $"Hp: {hp}";
                    lblmoni.Text = $"Pénz: {penz}";
                    pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.Cave;
                }
                else if (hp <= 0)
                {
                    lblHp.Text = $"Hp: {hp}";
                    xp = 0;
                    tbBeszol.Visible = false;
                    MessageBox.Show("meghaltál");
                    this.TitleScreen(sender, e);
                }
            }
            else if (level >= 4 && goblindefeat == false)
            {
                tbBeszol.Visible = true;
                lbllevel.Text = $"Level: {level}";
                lblxp.Text = $"Xp: {xp}";
                lblHp.Text = $"Hp: {hp}";
                mobhealth -= damage;
                tbBeszol.Text = "Olyan dagadt vagy könnyebb átlépni mint megkerülni.";
                lblmobhp.Text = $"hp: {mobhealth}";
                hp -= moblist[2].Damage;
                lblHp.Text = $"Hp: {hp}";
                if (hp > 0 && mobhealth <= 0)
                {
                    lblmobhp.Text = $"hp: 0";
                    tbBeszol.Visible = false;
                    MessageBox.Show($"Kinyiffantottál egy {moblist[2].Name}-t és {moblist[2].Xpittvanmar} xp-t kaptál meg {moblist[2].Penzamitadhamegolod}$-t");
                    goblindefeat = true;
                    defeat.Add(moblist[2]);
                    mobhealth = 0;
                    penz += moblist[2].Penzamitadhamegolod;
                    xp += moblist[2].Xpittvanmar;
                    while (xp >= 1000)
                    {
                        xp -= 1000;
                        level++;
                    }
                    btnhaggyabeken.Visible = false;
                    btnharc.Visible = false;
                    lblmobhp.Visible = false;
                    lblHp.Text = $"Hp: {hp}";
                    lblmoni.Text = $"Pénz: {penz}";
                    pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.Cave;
                }
                else if (hp <= 0)
                {
                    lblHp.Text = $"Hp: {hp}";
                    xp = 0;
                    tbBeszol.Visible = false;
                    MessageBox.Show("meghaltál");
                    this.TitleScreen(sender, e);
                }
            }
            else if (level >= 6 && paokdefeat == false)
            {
                tbBeszol.Visible = true;
                lbllevel.Text = $"Level: {level}";
                lblxp.Text = $"Xp: {xp}";
                lblHp.Text = $"Hp: {hp}";
                mobhealth -= damage;
                tbBeszol.Text = "Olyan vagy mint templomban az utálatos kép.";
                lblmobhp.Text = $"hp: {mobhealth}";
                hp -= moblist[3].Damage;
                lblHp.Text = $"Hp: {hp}";
                if (hp > 0 && mobhealth <= 0)
                {
                    lblmobhp.Text = $"hp: 0";
                    tbBeszol.Visible = false;
                    MessageBox.Show($"Kinyiffantottál egy {moblist[3].Name}-t és {moblist[3].Xpittvanmar} xp-t kaptál meg {moblist[3].Penzamitadhamegolod}$-t");
                    paokdefeat = true;
                    defeat.Add(moblist[3]);
                    mobhealth = 0;
                    penz += moblist[3].Penzamitadhamegolod;
                    xp += moblist[3].Xpittvanmar;
                    while (xp >= 1000)
                    {
                        xp -= 1000;
                        level++;
                    }
                    btnhaggyabeken.Visible = false;
                    btnharc.Visible = false;
                    lblmobhp.Visible = false;
                    lblHp.Text = $"Hp: {hp}";
                    lblmoni.Text = $"Pénz: {penz}";
                    pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.Cave;
                }
                else if (hp <= 0)
                {
                    lblHp.Text = $"Hp: {hp}";
                    xp = 0;
                    tbBeszol.Visible = false;
                    MessageBox.Show("meghaltál");
                    this.TitleScreen(sender, e);
                }
            }
            else if (level >= 10 && barnanedefeat == false)
            {
                tbBeszol.Visible = true;
                lbllevel.Text = $"Level: {level}";
                lblxp.Text = $"Xp: {xp}";
                lblHp.Text = $"Hp: {hp}";
                mobhealth -= damage;
                tbBeszol.Text = "Több AI-t használtál mint ami a feladatban megvolt adva.";
                lblmobhp.Text = $"hp: {mobhealth}";
                hp -= moblist[4].Damage;
                lblHp.Text = $"Hp: {hp}";
                if (hp > 0 && mobhealth <= 0)
                {
                    lblmobhp.Text = $"hp: 0";
                    tbBeszol.Visible = false;
                    MessageBox.Show($"Kinyiffantottál egy {moblist[4].Name}-t és {moblist[4].Xpittvanmar} xp-t kaptál meg {moblist[4].Penzamitadhamegolod}$-t");
                    barnanedefeat = true;
                    defeat.Add(moblist[4]);
                    mobhealth = 0;
                    penz += moblist[4].Penzamitadhamegolod;
                    xp += moblist[4].Xpittvanmar;
                    while (xp >= 1000)
                    {
                        xp -= 1000;
                        level++;
                    }
                    btnhaggyabeken.Visible = false;
                    btnharc.Visible = false;
                    lblmobhp.Visible = false;
                    lblHp.Text = $"Hp: {hp}";
                    lblmoni.Text = $"Pénz: {penz}";
                    pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.Cave;
                }
                else if (hp <= 0)
                {
                    lblHp.Text = $"Hp: {hp}";
                    xp = 0;
                    tbBeszol.Visible = false;
                    MessageBox.Show("meghaltál");
                    this.TitleScreen(sender, e);
                }
            }
        }

        private void Elfutás(object sender, EventArgs e)
        {
            //jo buzi vagy fr
            tbBeszol.Visible = false;
            pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.Cave;
            tbMondvalamit.Visible = true;
            tbMondvalamit.Text = "elfuttottál (jo béna vagy)";
            btnBcaktoTown.Visible = true;
            btnharc.Visible = false;
            btnhaggyabeken.Visible = false;
            btnjovana.Visible = false;
            lblmobhp.Visible = false;
        }
        private void Elfutásgym(object sender, EventArgs e)
        {
            tbBeszol.Visible = false;
            pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.bgybuszmeg;
            tbMondvalamit.Visible = true;
            tbMondvalamit.Text = "elfuttottál (jo béna vagy)";
            btnBcaktoTown.Visible = true;
            btnharc.Visible = false;
            btnhaggyabeken.Visible = false;
            btnjovana.Visible = false;
            lblmobhp.Visible = false;
            btnHarcmasik.Visible = false;
        }

        private void Bgybuszmeg(object sender, EventArgs e)
        {
            //na idefigyu ez majdnem ugyanaz mint a felso de esku h nem ugyanaz meg ez tarining ugye aze nem ugyanaz,
            //DE NEKEM NE VITATKOZZÁ (igen skizofrén vagyok)

            btnjovanahaggya.Visible = true;
            btnHarcmasik.Visible = true;
            lblmobhp.Visible = true;

            if (slimedefeat == true || lbCave.SelectedIndex == 0)
            {
                tbBeszol.Visible = true;
                lblHp.Text = $"Hp: {hp}";
                lblmobhp.Text = $"hp: {mobhealth}";
                mobhealth -= damage;
                tbBeszol.Text = "cigány vagy.";
                hp -= moblist[0].Damage;
                lblHp.Text = $"Hp: {hp}";
                lblmobhp.Text = $"hp: {mobhealth}";
                if (hp > 0 && mobhealth <= 0)
                {
                    lblmobhp.Text = $"hp: 0";
                    tbBeszol.Visible = false;
                    lbllevel.Text = $"Level: {level}";
                    lblxp.Text = $"Xp: {xp}";
                    mobhealth = 0;
                    MessageBox.Show($"Kinyiffantottál egy {moblist[0].Name}-t és {moblist[0].Xpittvanmar} xp-t kaptál meg {moblist[0].Penzamitadhamegolod}$-t");
                    penz += moblist[0].Penzamitadhamegolod;
                    xp += moblist[0].Xpittvanmar;
                    while (xp >= 1000)
                    {
                        xp -= 1000;
                        level++;
                    }
                    btnjovanahaggya.Visible = false;
                    btnHarcmasik.Visible = false;
                    lblmobhp.Visible = false;
                    lblHp.Text = $"Hp: {hp}";
                    lblmoni.Text = $"Pénz: {penz}";
                    pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.bgybuszmeg;
                }
                else if (hp <= 0)
                {
                    tbBeszol.Visible = false;
                    lblHp.Text = $"Hp: {hp}";
                    MessageBox.Show("meghaltál");
                    this.TitleScreen(sender, e);
                }
            }
             else if (skeletondefeat == false || lbCave.SelectedIndex == 1)
            {
                tbBeszol.Visible = true;
                lbllevel.Text = $"Level: {level}";
                lblxp.Text = $"Xp: {xp}";
                mobhealth -= damage;
                tbBeszol.Text = "olyan csillogás van a szemedbe amilyet a meleg európai pornóban láttam csak egy faszi szemében.";
                lblHp.Text = $"Hp: {hp}";
                lblmobhp.Text = $"hp: {mobhealth}";
                hp -= moblist[1].Damage;
                lblHp.Text = $"Hp: {hp}";
                lblmobhp.Text = $"hp: {mobhealth}";
                if (hp > 0 && mobhealth <= 0)
                {
                    lblmobhp.Text = $"hp: 0";
                    tbBeszol.Visible = false;
                    MessageBox.Show($"Kinyiffantottál egy {moblist[1].Name}-t és {moblist[1].Xpittvanmar} xp-t kaptál meg {moblist[1].Penzamitadhamegolod}$-t");
                    mobhealth = 0;
                    penz += moblist[1].Penzamitadhamegolod;
                    xp += moblist[1].Xpittvanmar;
                    while (xp >= 1000)
                    {
                        xp -= 1000;
                        level++;
                    }
                    btnjovanahaggya.Visible = false;
                    btnHarcmasik.Visible = false;
                    lblmobhp.Visible = false;
                    lblHp.Text = $"Hp: {hp}";
                    lblmoni.Text = $"Pénz: {penz}";
                    pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.bgybuszmeg;
                }
                else if (hp <= 0)
                {
                    lblHp.Text = $"Hp: {hp}";
                    tbBeszol.Visible = false;
                    MessageBox.Show("meghaltál");
                    this.TitleScreen(sender, e);
                }
            }
            else if (goblindefeat == false || lbCave.SelectedIndex == 2)
            {
                tbBeszol.Visible = true;
                lblmobhp.Text = $"hp: {mobhealth}";
                lbllevel.Text = $"Level: {level}";
                lblxp.Text = $"Xp: {xp}";
                lblHp.Text = $"Hp: {hp}";
                tbBeszol.Text = "Olyan dagadt vagy könnyebb átlépni mint megkerülni.";
                mobhealth -= damage;
                lblmobhp.Text = $"hp: {mobhealth}";
                hp -= moblist[2].Damage;
                lblHp.Text = $"Hp: {hp}";
                if (hp > 0 && mobhealth <= 0)
                {
                    lblmobhp.Text = $"hp: 0";
                    tbBeszol.Visible = false;
                    MessageBox.Show($"Kinyiffantottál egy {moblist[2].Name}-t és {moblist[2].Xpittvanmar} xp-t kaptál meg {moblist[2].Penzamitadhamegolod}$-t");
                    goblindefeat = true;
                    defeat.Add(moblist[2]);
                    mobhealth = 0;
                    penz += moblist[2].Penzamitadhamegolod;
                    xp += moblist[2].Xpittvanmar;
                    while (xp >= 1000)
                    {
                        xp -= 1000;
                        level++;
                    }
                    btnjovanahaggya.Visible = false;
                    btnHarcmasik.Visible = false;
                    lblmobhp.Visible = false;
                    lblHp.Text = $"Hp: {hp}";
                    lblmoni.Text = $"Pénz: {penz}";
                    pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.bgybuszmeg;
                }
                else if (hp <= 0)
                {
                    lblHp.Text = $"Hp: {hp}";
                    tbBeszol.Visible = false;
                    MessageBox.Show("meghaltál");
                    this.TitleScreen(sender, e);
                }
            }
            else if (paokdefeat == false || lbCave.SelectedIndex == 3)
            {
                tbBeszol.Visible = true;
                lblmobhp.Text = $"hp: {mobhealth}";
                lbllevel.Text = $"Level: {level}";
                lblxp.Text = $"Xp: {xp}";
                lblHp.Text = $"Hp: {hp}";
                tbBeszol.Text = "Olyan vagy mint templomban az utálatos kép.";
                mobhealth -= damage;
                lblmobhp.Text = $"hp: {mobhealth}";
                hp -= moblist[3].Damage;
                lblHp.Text = $"Hp: {hp}";
                if (hp > 0 && mobhealth <= 0)
                {
                    lblmobhp.Text = $"hp: 0";
                    tbBeszol.Visible = false;
                    MessageBox.Show($"Kinyiffantottál egy {moblist[3].Name}-t és {moblist[3].Xpittvanmar} xp-t kaptál meg {moblist[3].Penzamitadhamegolod}$-t");
                    paokdefeat = true;
                    defeat.Add(moblist[3]);
                    mobhealth = 0;
                    penz += moblist[3].Penzamitadhamegolod;
                    xp += moblist[3].Xpittvanmar;
                    while (xp >= 1000)
                    {
                        xp -= 1000;
                        level++;
                    }
                    btnjovanahaggya.Visible = false;
                    btnHarcmasik.Visible = false;
                    lblmobhp.Visible = false;
                    lblHp.Text = $"Hp: {hp}";
                    lblmoni.Text = $"Pénz: {penz}";
                    pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.bgybuszmeg;
                }
                else if (hp <= 0)
                {
                    lblHp.Text = $"Hp: {hp}";
                    tbBeszol.Visible = false;
                    MessageBox.Show("meghaltál");
                    this.TitleScreen(sender, e);
                }
            }
            else if (barnanedefeat == false || lbCave.SelectedIndex == 4)
            {
                tbBeszol.Visible = true;
                lblmobhp.Text = $"hp: {mobhealth}";
                lbllevel.Text = $"Level: {level}";
                lblxp.Text = $"Xp: {xp}";
                lblHp.Text = $"Hp: {hp}";
                tbBeszol.Text = "Több AI-t használtál mint ami a feladatban megvolt adva.";
                mobhealth -= damage;
                lblmobhp.Text = $"hp: {mobhealth}";
                hp -= moblist[4].Damage;
                lblHp.Text = $"Hp: {hp}";
                if (hp > 0 && mobhealth <= 0)
                {
                    lblmobhp.Text = $"hp: 0";
                    tbBeszol.Visible = false;
                    MessageBox.Show($"Kinyiffantottál egy {moblist[4].Name}-t és {moblist[4].Xpittvanmar} xp-t kaptál meg {moblist[4].Penzamitadhamegolod}$-t");
                    defeat.Add(moblist[4]);
                    mobhealth = 0;
                    penz += moblist[4].Penzamitadhamegolod;
                    xp += moblist[4].Xpittvanmar;
                    while (xp >= 1000)
                    {
                        xp -= 1000;
                        level++;
                    }
                    btnjovanahaggya.Visible = false;
                    btnHarcmasik.Visible = false;
                    lblmobhp.Visible = false;
                    lblHp.Text = $"Hp: {hp}";
                    lblmoni.Text = $"Pénz: {penz}";
                    pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.bgybuszmeg;
                }
                else if (hp <= 0)
                {
                    lblHp.Text = $"Hp: {hp}";
                    tbBeszol.Visible = false;
                    MessageBox.Show("meghaltál");
                    this.TitleScreen(sender, e);
                }
            }

        }
        public void Bgybuszmegloadin(object sender, EventArgs e)
        {
            btnHarcmasik.Visible = true;
            btnhaggyabeken.Visible = true;
            lbCave.Visible = true;
            btnBcaktoTown.Visible = true;
            pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.bgybuszmeg;
            btnTraining.Visible = false;
            btnShop.Visible = false;
            lbCave.Items.Clear();
            for (int i = 0; i < defeat.Count; i++)
            {
                lbCave.Items.Add($"{defeat[i].Name} - Dmg: {defeat[i].Damage}- Hp: {defeat[i].Health} - Xp: {defeat[i].Xpittvanmar} - Pénz: {defeat[i].Penzamitadhamegolod}$");
            }
        }
        public void BgybuszmegChoose(object sender, EventArgs e)
        {

            //ez ize amugy a mobok kiválasztása a listboxban, hogy melyiket akarod verni, de ez csak display
            if (lbCave.SelectedItem == null)
            {
                return;
            }
            switch (lbCave.Items.IndexOf(lbCave.SelectedItem))
            {
                case 0:
                    lblmobhp.Visible = true;
                    pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.slimak;
                    mobhealth = moblist[0].Health;
                    lblmobhp.Text = $"hp: {mobhealth}";
                    break;
                case 1:
                    lblmobhp.Visible = true;
                    pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.skeleton;
                    mobhealth = moblist[1].Health;
                    lblmobhp.Text = $"hp: {mobhealth}";
                    break;
                case 2:
                    lblmobhp.Visible = true;
                    pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.goblingeci;
                    mobhealth = moblist[2].Health;
                    lblmobhp.Text = $"hp: {mobhealth}";
                    break;
                case 3:
                    lblmobhp.Visible = true;
                    pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.paok;
                    mobhealth = moblist[3].Health;
                    lblmobhp.Text = $"hp: {mobhealth}";
                    break;
                case 4:lblmobhp.Visible = true;
                    pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.barane;
                    mobhealth = moblist[4].Health;
                    lblmobhp.Text = $"hp: {mobhealth}";
                    break;
                default:
                    pbMain.Image = tlotdREMAKEEEEEEE.Properties.Resources.bgybuszmeg;
                    break;
            }
        }
    }
}