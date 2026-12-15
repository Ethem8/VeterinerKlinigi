namespace VeterinerKlinigi.UI.Formlar
{
    partial class RandevularFormu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            takvim = new DevExpress.XtraScheduler.SchedulerControl();
            depo = new DevExpress.XtraScheduler.SchedulerDataStorage(components);
            pnlUst = new DevExpress.XtraEditors.PanelControl();
            dtGun = new DevExpress.XtraEditors.DateEdit();
            cmbGorunum = new DevExpress.XtraEditors.ComboBoxEdit();
            btnBugun = new DevExpress.XtraEditors.SimpleButton();
            btnYeni = new DevExpress.XtraEditors.SimpleButton();
            btnGeldi = new DevExpress.XtraEditors.SimpleButton();
            btnTamamlandi = new DevExpress.XtraEditors.SimpleButton();
            btnGelmedi = new DevExpress.XtraEditors.SimpleButton();
            btnIptal = new DevExpress.XtraEditors.SimpleButton();
            btnMuayene = new DevExpress.XtraEditors.SimpleButton();
            lblOzet = new DevExpress.XtraEditors.LabelControl();
            lblRenkler = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)takvim).BeginInit();
            ((System.ComponentModel.ISupportInitialize)depo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlUst).BeginInit();
            pnlUst.SuspendLayout();
            SuspendLayout();
            //
            // takvim
            //
            takvim.DataStorage = depo;
            takvim.Dock = System.Windows.Forms.DockStyle.Fill;
            takvim.Name = "takvim";
            takvim.EditAppointmentFormShowing += takvim_EditAppointmentFormShowing;
            takvim.AppointmentViewInfoCustomizing += takvim_AppointmentViewInfoCustomizing;
            takvim.PopupMenuShowing += takvim_PopupMenuShowing;
            takvim.VisibleIntervalChanged += takvim_VisibleIntervalChanged;
            //
            // pnlUst
            //
            pnlUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlUst.Controls.Add(dtGun);
            pnlUst.Controls.Add(cmbGorunum);
            pnlUst.Controls.Add(btnBugun);
            pnlUst.Controls.Add(btnYeni);
            pnlUst.Controls.Add(btnGeldi);
            pnlUst.Controls.Add(btnTamamlandi);
            pnlUst.Controls.Add(btnGelmedi);
            pnlUst.Controls.Add(btnIptal);
            pnlUst.Controls.Add(btnMuayene);
            pnlUst.Controls.Add(lblOzet);
            pnlUst.Controls.Add(lblRenkler);
            pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new System.Drawing.Size(1200, 76);
            //
            // dtGun
            //
            dtGun.Location = new System.Drawing.Point(10, 13);
            dtGun.Name = "dtGun";
            dtGun.Size = new System.Drawing.Size(130, 24);
            dtGun.EditValueChanged += dtGun_EditValueChanged;
            //
            // cmbGorunum
            //
            cmbGorunum.Location = new System.Drawing.Point(150, 13);
            cmbGorunum.Name = "cmbGorunum";
            cmbGorunum.Size = new System.Drawing.Size(140, 24);
            cmbGorunum.SelectedIndexChanged += cmbGorunum_SelectedIndexChanged;
            //
            // btnBugun
            //
            btnBugun.Location = new System.Drawing.Point(300, 10);
            btnBugun.Name = "btnBugun";
            btnBugun.Size = new System.Drawing.Size(70, 30);
            btnBugun.Text = "Bugün";
            btnBugun.Click += btnBugun_Click;
            //
            // btnYeni
            //
            btnYeni.Location = new System.Drawing.Point(386, 10);
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new System.Drawing.Size(110, 30);
            btnYeni.Text = "Yeni Randevu";
            btnYeni.Click += btnYeni_Click;
            //
            // btnGeldi
            //
            btnGeldi.Location = new System.Drawing.Point(512, 10);
            btnGeldi.Name = "btnGeldi";
            btnGeldi.Size = new System.Drawing.Size(70, 30);
            btnGeldi.Text = "Geldi";
            btnGeldi.Click += btnGeldi_Click;
            //
            // btnTamamlandi
            //
            btnTamamlandi.Location = new System.Drawing.Point(588, 10);
            btnTamamlandi.Name = "btnTamamlandi";
            btnTamamlandi.Size = new System.Drawing.Size(90, 30);
            btnTamamlandi.Text = "Tamamlandı";
            btnTamamlandi.Click += btnTamamlandi_Click;
            //
            // btnGelmedi
            //
            btnGelmedi.Location = new System.Drawing.Point(684, 10);
            btnGelmedi.Name = "btnGelmedi";
            btnGelmedi.Size = new System.Drawing.Size(75, 30);
            btnGelmedi.Text = "Gelmedi";
            btnGelmedi.Click += btnGelmedi_Click;
            //
            // btnIptal
            //
            btnIptal.Location = new System.Drawing.Point(765, 10);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new System.Drawing.Size(75, 30);
            btnIptal.Text = "İptal Et";
            btnIptal.Click += btnIptal_Click;
            //
            // btnMuayene
            //
            btnMuayene.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnMuayene.Appearance.Options.UseFont = true;
            btnMuayene.Location = new System.Drawing.Point(850, 10);
            btnMuayene.Name = "btnMuayene";
            btnMuayene.Size = new System.Drawing.Size(120, 30);
            btnMuayene.Text = "Muayene Başlat";
            btnMuayene.Click += btnMuayene_Click;
            //
            // lblOzet
            //
            lblOzet.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            lblOzet.Appearance.Options.UseFont = true;
            lblOzet.Location = new System.Drawing.Point(984, 17);
            lblOzet.Name = "lblOzet";
            lblOzet.Text = "Bugün 0 randevu";
            //
            // lblRenkler
            //
            lblRenkler.AllowHtmlString = true;
            lblRenkler.Location = new System.Drawing.Point(12, 50);
            lblRenkler.Name = "lblRenkler";
            lblRenkler.Text = "Renkler:  <backcolor=255,224,178>  Geldi  </backcolor>   <backcolor=200,230,201>  Tamamlandı  </backcolor>   <backcolor=255,205,210>  Gelmedi  </backcolor>   <backcolor=224,224,224>  İptal  </backcolor>      Randevuyu açmak veya düzenlemek için üzerine çift tıklayın.";
            //
            // RandevularFormu
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1100, 640);
            Controls.Add(takvim);
            Controls.Add(pnlUst);
            Name = "RandevularFormu";
            Text = "Randevular";
            Load += RandevularFormu_Load;
            ((System.ComponentModel.ISupportInitialize)takvim).EndInit();
            ((System.ComponentModel.ISupportInitialize)depo).EndInit();
            ((System.ComponentModel.ISupportInitialize)pnlUst).EndInit();
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraScheduler.SchedulerControl takvim;
        private DevExpress.XtraScheduler.SchedulerDataStorage depo;
        private DevExpress.XtraEditors.PanelControl pnlUst;
        private DevExpress.XtraEditors.DateEdit dtGun;
        private DevExpress.XtraEditors.ComboBoxEdit cmbGorunum;
        private DevExpress.XtraEditors.SimpleButton btnBugun;
        private DevExpress.XtraEditors.SimpleButton btnYeni;
        private DevExpress.XtraEditors.SimpleButton btnGeldi;
        private DevExpress.XtraEditors.SimpleButton btnTamamlandi;
        private DevExpress.XtraEditors.SimpleButton btnGelmedi;
        private DevExpress.XtraEditors.SimpleButton btnIptal;
        private DevExpress.XtraEditors.SimpleButton btnMuayene;
        private DevExpress.XtraEditors.LabelControl lblOzet;
        private DevExpress.XtraEditors.LabelControl lblRenkler;
    }
}
