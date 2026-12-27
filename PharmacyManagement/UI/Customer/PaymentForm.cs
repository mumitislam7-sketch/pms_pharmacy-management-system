using System;
using System.Drawing;
using System.Windows.Forms;

namespace PharmacyApp.UI
{
    public sealed class PaymentForm : Form
    {
        private readonly decimal subtotal;
        private readonly RadioButton card = new RadioButton { Text="Card", Checked=true, AutoSize=true };
        private readonly RadioButton cod = new RadioButton { Text="Cash on delivery (+৳10)", AutoSize=true };
        private readonly RadioButton mobile = new RadioButton { Text="Mobile banking", AutoSize=true };
        private readonly ComboBox provider = new ComboBox { DropDownStyle=ComboBoxStyle.DropDownList };
        private readonly TextBox phone = new TextBox();
        private readonly TextBox number = new TextBox();
        private readonly TextBox expiry = new TextBox();
        private readonly TextBox cvv = new TextBox();
        private readonly PictureBox methodImage = new PictureBox { SizeMode=PictureBoxSizeMode.Zoom, BackColor=Color.FromArgb(246,247,250) };
        private readonly RadioButton dhaka = new RadioButton { Text="Dhaka (৳70)", Checked=true, AutoSize=true };
        private readonly RadioButton outside = new RadioButton { Text="Outside Dhaka (৳120)", AutoSize=true };
        private readonly Label total = new Label { AutoSize=true, Font=new Font("Segoe UI",14,FontStyle.Bold), ForeColor=Color.FromArgb(36,54,75) };
        public decimal DeliveryCharge => dhaka.Checked ? 70m : 120m;
        public decimal TotalAmount => subtotal + DeliveryCharge + (cod.Checked ? 10m : 0m);
        public string SelectedMethod => cod.Checked ? "COD" : mobile.Checked ? Convert.ToString(provider.SelectedItem) : "Card";

        public PaymentForm(decimal subtotal, string districtName)
        {
            this.subtotal=subtotal; Text="Payment"; ClientSize=new Size(760,510); StartPosition=FormStartPosition.CenterParent;
            FormIcon.Apply(this);
            FormBorderStyle=FormBorderStyle.FixedDialog; MaximizeBox=MinimizeBox=false; BackColor=Color.FromArgb(250,247,253); Font=new Font("Segoe UI",10);
            Controls.Add(new Label { Text="Payment",Location=new Point(24,18),AutoSize=true,Font=new Font("Segoe UI",20,FontStyle.Bold),ForeColor=Color.FromArgb(36,54,75) });
            var methods=new Panel { Location=new Point(20,65),Size=new Size(225,350),BackColor=Color.White,Padding=new Padding(18) };
            var details=new Panel { Location=new Point(260,65),Size=new Size(480,350),BackColor=Color.White,Padding=new Padding(20) };
            Controls.Add(methods);Controls.Add(details);
            methods.Controls.Add(new Label { Text="Choose method",Location=new Point(16,14),AutoSize=true,Font=new Font("Segoe UI",12,FontStyle.Bold) });
            card.Location=new Point(18,58);cod.Location=new Point(18,104);mobile.Location=new Point(18,150);methods.Controls.AddRange(new Control[]{card,cod,mobile});
            details.Controls.Add(new Label { Text="Card details",Location=new Point(18,14),AutoSize=true,Font=new Font("Segoe UI",12,FontStyle.Bold) });
            number.SetBounds(18,55,420,38);number.Text="Card number";expiry.SetBounds(18,110,200,38);expiry.Text="MM / YY";cvv.SetBounds(238,110,200,38);cvv.Text="Security code";
            provider.SetBounds(18,55,420,38);provider.Items.AddRange(new object[]{"bKash","Nagad","Upay"});provider.SelectedIndex=0;
            phone.SetBounds(18,108,420,38);phone.Text="Mobile banking phone number";
            methodImage.SetBounds(18,165,420,145);
            details.Controls.AddRange(new Control[]{number,expiry,cvv,provider,phone,methodImage});
            var delivery=new GroupBox { Text="Delivery area",Location=new Point(20,425),Size=new Size(350,55) };dhaka.Location=new Point(12,22);outside.Location=new Point(155,22);delivery.Controls.AddRange(new Control[]{dhaka,outside});Controls.Add(delivery);
            outside.Checked=!string.Equals(districtName,"Dhaka",StringComparison.OrdinalIgnoreCase);
            total.Location=new Point(390,436);Controls.Add(total);
            foreach(var r in new[]{card,cod,mobile,dhaka,outside})r.CheckedChanged+=(s,e)=>RefreshPanel();
            var pay=new Button { Text="Pay",Location=new Point(610,425),Size=new Size(130,50),BackColor=Color.FromArgb(139,95,191),ForeColor=Color.White,FlatStyle=FlatStyle.Flat };
            pay.Click+=(s,e)=>{if(mobile.Checked&&string.IsNullOrWhiteSpace(phone.Text)){MessageBox.Show(this,"Enter the mobile banking phone number.");return;}DialogResult=DialogResult.OK;};Controls.Add(pay);RefreshPanel();
        }
        private void RefreshPanel(){number.Visible=expiry.Visible=cvv.Visible=card.Checked;provider.Visible=phone.Visible=mobile.Checked;methodImage.Image=LoadMethodImage();total.Text="Total: ৳"+TotalAmount.ToString("0.00");}
        private Image LoadMethodImage(){string file=card.Checked?"payment-cards-resized.png":mobile.Checked?"payment-mobile.png":"payment-cod.png";string path=System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Resources",file);try{return Image.FromFile(path);}catch{return null;}}
    }
}
