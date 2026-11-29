using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;


namespace Yaris_Swap
{
  public class Form1 : Form
  {
    private string adressealternative1;
    private string adressealternative2;
    private string adressealternative3;
    private string adressealternative4;
    private string adressealternative5;
    private string adressealternative6;
    //private string Serial2;
    private string ongarde;
    private Random rndpetit = new Random((int) DateTime.Now.Ticks);
    private Random rndgros = new Random((int) DateTime.Now.Ticks);
    public int noOfHashes;
    public int iconSize;
    public Image gameIcon;
    public int gameTypeInt;
    private string fileWExt;
    private IContainer components = (IContainer) null;
    private OpenFileDialog OFD1;
    private SaveFileDialog saveFileDialog;
    private Button Open;
    private GroupBox Groupe1;
    private TextBox adresse;
    private Label label1;
    private Button Ouvrirfichier;
    private Label label3;
    private Button Ouvrirdossier;

    private void Form1_Load(object sender, EventArgs e) => Form1.GlobalVariables.FilePath = "";

    public Form1() => this.InitializeComponent();

    private void button2_Click(object sender, EventArgs e)
    {
      this.OFD1.FileName = "";
      this.OFD1.Title = "Sois sympa et trouve mon TAG B#RDEL DE M*RDE !";
      this.OFD1.Filter = "DFF (*.dff)|*.dff";
      int num = (int) this.OFD1.ShowDialog();
      Path.GetExtension(this.OFD1.FileName);
      if (this.OFD1.FileName != "")
      {
        Form1.GlobalVariables.FilePath = this.OFD1.FileName;
        string filePath = Form1.GlobalVariables.FilePath;
        Form1.EndianIO endianIo = new Form1.EndianIO(Form1.GlobalVariables.FilePath, Form1.EndianType.BigEndian);
        endianIo.Open();
        endianIo.In.BaseStream.Position = 153L;
        string str1 = this.HexString2Ascii(Form1.conversions.HexToAscii(endianIo.In.ReadBytes((int) byte.MaxValue)));
        this.adresse.Text = str1;
        this.ongarde = str1;
        endianIo.In.BaseStream.Position = 153L;
        Form1.conversions.HexToAscii(endianIo.In.ReadBytes(20));
        endianIo.In.BaseStream.Position = 173L;
        string str2 = this.HexString2Ascii(Form1.conversions.HexToAscii(endianIo.In.ReadBytes(235)));
        this.adressealternative1 = str1;
        this.adressealternative2 = "O:\\101_Archives Suivi Affaires\\" + str2;
        this.adressealternative3 = "Q:\\6_Suivi-Affaires\\" + str2;
        this.adressealternative4 = "O:\\102_Achives DC0042\\" + str2;
        this.adressealternative5 = "Q:\\6_Suivi-Affaires\\3_DC0042\\" + str2;
        this.adressealternative6 = "E:\\101_Archives Suivi Affaires\\" + str2;
        this.fileWExt = Path.GetFileNameWithoutExtension(this.OFD1.FileName);
        this.Ouvrirfichier.Enabled = true;
        this.Ouvrirdossier.Enabled = true;
        this.Groupe1.Enabled = true;
        this.adresse.Text = this.ongarde;
        endianIo.Close();
      }
      else
      {
        this.fileWExt = "";
        this.adresse.Text = "";
        this.Ouvrirfichier.Enabled = false;
        this.Ouvrirdossier.Enabled = false;
        this.Groupe1.Enabled = false;
      }
    }

    private string HexString2Ascii(string hexString)
    {
      StringBuilder stringBuilder = new StringBuilder();
      for (int startIndex = 0; startIndex <= hexString.Length - 2; startIndex += 2)
        stringBuilder.Append(Convert.ToString(Convert.ToChar(int.Parse(hexString.Substring(startIndex, 2), NumberStyles.HexNumber))));
      return stringBuilder.ToString();
    }

    public static byte[] FlipBytesBy8(byte[] imput)
    {
      byte[] numArray = new byte[imput.Length];
      int num1 = imput.Length - 8;
      int num2 = 0;
      for (int index1 = 0; index1 < imput.Length / 8; ++index1)
      {
        for (int index2 = 0; index2 < 8; ++index2)
          numArray[num2 + index2] = imput[num1 + index2];
        num1 -= 8;
        num2 += 8;
      }
      return numArray;
    }

    private void Adresse_Click(object sender, EventArgs e)
    {
      Process.Start(this.adresse.Text + "/" + this.fileWExt + ".tag");
    }

    private void button1_Click(object sender, EventArgs e)
    {
      if (File.Exists(this.adresse.Text))
      {
        Process.Start(new ProcessStartInfo(this.adresse.Text, ""));
      }
      else
      {
        this.adresse.Text = this.adressealternative1;
        if (File.Exists(this.adressealternative1))
        {
          Process.Start(new ProcessStartInfo(this.adressealternative1, ""));
        }
        else
        {
          this.adresse.Text = this.adressealternative2;
          if (File.Exists(this.adressealternative2))
          {
            Process.Start(new ProcessStartInfo(this.adressealternative2, ""));
          }
          else
          {
            this.adresse.Text = this.adressealternative3;
            if (File.Exists(this.adressealternative3))
            {
              Process.Start(new ProcessStartInfo(this.adressealternative3, ""));
            }
            else
            {
              this.adresse.Text = this.adressealternative4;
              if (File.Exists(this.adressealternative4))
              {
                Process.Start(new ProcessStartInfo(this.adressealternative4, ""));
              }
              else
              {
                this.adresse.Text = this.adressealternative5;
                if (File.Exists(this.adressealternative5))
                {
                  Process.Start(new ProcessStartInfo(this.adressealternative5, ""));
                }
                else
                {
                  this.adresse.Text = this.adressealternative6;
                  if (File.Exists(this.adressealternative6))
                  {
                    Process.Start(new ProcessStartInfo(this.adressealternative6, ""));
                  }
                  else
                  {
                    this.Ouvrirfichier.Enabled = false;
                    int num = (int) MessageBox.Show("Arf...\nLe fichier n'existe plus... dommage.\nTente de rechercher le dossier, sait-on jamais.");
                    this.adresse.Text = this.ongarde;
                  }
                }
              }
            }
          }
        }
      }
    }

    private void dossier_Click(object sender, EventArgs e)
    {
      string adressealternative1 = this.adressealternative1;
      string str1 = adressealternative1.Substring(0, adressealternative1.Length - 1);
      int num1 = 0;
      int num2 = 0;
      while (num1 != 1)
      {
        if (str1[str1.Length - 1] == '\\')
          num1 = 1;
        else
          str1 = str1.Substring(0, str1.Length - 1);
        ++num2;
      }
      if (Directory.Exists(str1))
      {
        Process.Start(new ProcessStartInfo(str1, ""));
      }
      else
      {
        string adressealternative2 = this.adressealternative2;
        string str2 = adressealternative2.Substring(0, adressealternative2.Length - 1);
        int num3 = 0;
        int num4 = 0;
        while (num3 != 1)
        {
          if (str2[str2.Length - 1] == '\\')
            num3 = 1;
          else
            str2 = str2.Substring(0, str2.Length - 1);
          ++num4;
        }
        if (Directory.Exists(str2))
        {
          Process.Start(new ProcessStartInfo(str2, ""));
        }
        else
        {
          string adressealternative3 = this.adressealternative3;
          string str3 = adressealternative3.Substring(0, adressealternative3.Length - 1);
          int num5 = 0;
          int num6 = 0;
          while (num5 != 1)
          {
            if (str3[str3.Length - 1] == '\\')
              num5 = 1;
            else
              str3 = str3.Substring(0, str3.Length - 1);
            ++num6;
          }
          if (Directory.Exists(str3))
          {
            Process.Start(new ProcessStartInfo(str3, ""));
          }
          else
          {
            string adressealternative4 = this.adressealternative4;
            string str4 = adressealternative4.Substring(0, adressealternative4.Length - 1);
            int num7 = 0;
            int num8 = 0;
            while (num7 != 1)
            {
              if (str4[str4.Length - 1] == '\\')
                num7 = 1;
              else
                str4 = str4.Substring(0, str4.Length - 1);
              ++num8;
            }
            if (Directory.Exists(str4))
            {
              Process.Start(new ProcessStartInfo(str4, ""));
            }
            else
            {
              string adressealternative5 = this.adressealternative5;
              string str5 = adressealternative5.Substring(0, adressealternative5.Length - 1);
              int num9 = 0;
              int num10 = 0;
              while (num9 != 1)
              {
                if (str5[str5.Length - 1] == '\\')
                  num9 = 1;
                else
                  str5 = str5.Substring(0, str5.Length - 1);
                ++num10;
              }
              if (Directory.Exists(str5))
              {
                Process.Start(new ProcessStartInfo(str5, ""));
              }
              else
              {
                string adressealternative6 = this.adressealternative6;
                string str6 = adressealternative6.Substring(0, adressealternative6.Length - 1);
                int num11 = 0;
                int num12 = 0;
                while (num11 != 1)
                {
                  if (str6[str6.Length - 1] == '\\')
                    num11 = 1;
                  else
                    str6 = str6.Substring(0, str6.Length - 1);
                  ++num12;
                }
                if (Directory.Exists(str6))
                {
                  Process.Start(new ProcessStartInfo(str6, ""));
                }
                else
                {
                  this.Ouvrirfichier.Enabled = false;
                  this.Ouvrirdossier.Enabled = false;
                  this.Groupe1.Enabled = false;
                  int num13 = (int) MessageBox.Show("Pas de bol !\nLe dossier contenant ce fichier source n'existe plus... (re)dommage.");
                  this.adresse.Text = this.ongarde;
                }
              }
            }
          }
        }
      }
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing && this.components != null)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
            this.Open = new System.Windows.Forms.Button();
            this.Groupe1 = new System.Windows.Forms.GroupBox();
            this.Ouvrirdossier = new System.Windows.Forms.Button();
            this.Ouvrirfichier = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.adresse = new System.Windows.Forms.TextBox();
            this.OFD1 = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialog = new System.Windows.Forms.SaveFileDialog();
            this.label3 = new System.Windows.Forms.Label();
            this.Groupe1.SuspendLayout();
            this.SuspendLayout();
            // 
            // Open
            // 
            this.Open.BackColor = System.Drawing.SystemColors.Control;
            this.Open.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Open.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Open.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.Open.Location = new System.Drawing.Point(16, 12);
            this.Open.Name = "Open";
            this.Open.Size = new System.Drawing.Size(1063, 27);
            this.Open.TabIndex = 6;
            this.Open.Text = "Ouvrir fichier .DFF";
            this.Open.UseVisualStyleBackColor = false;
            this.Open.Click += new System.EventHandler(this.button2_Click);
            // 
            // Groupe1
            // 
            this.Groupe1.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.Groupe1.Controls.Add(this.Ouvrirdossier);
            this.Groupe1.Controls.Add(this.Ouvrirfichier);
            this.Groupe1.Controls.Add(this.label1);
            this.Groupe1.Controls.Add(this.adresse);
            this.Groupe1.Enabled = false;
            this.Groupe1.Location = new System.Drawing.Point(16, 45);
            this.Groupe1.Name = "Groupe1";
            this.Groupe1.Size = new System.Drawing.Size(1063, 82);
            this.Groupe1.TabIndex = 9;
            this.Groupe1.TabStop = false;
            this.Groupe1.Enter += new System.EventHandler(this.FilePlot_Enter);
            // 
            // Ouvrirdossier
            // 
            this.Ouvrirdossier.BackColor = System.Drawing.SystemColors.Control;
            this.Ouvrirdossier.Enabled = false;
            this.Ouvrirdossier.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Ouvrirdossier.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Ouvrirdossier.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.Ouvrirdossier.Location = new System.Drawing.Point(533, 14);
            this.Ouvrirdossier.Name = "Ouvrirdossier";
            this.Ouvrirdossier.Size = new System.Drawing.Size(518, 27);
            this.Ouvrirdossier.TabIndex = 106;
            this.Ouvrirdossier.Text = "Recherche du dossier (pour autre format)";
            this.Ouvrirdossier.UseVisualStyleBackColor = false;
            this.Ouvrirdossier.Click += new System.EventHandler(this.dossier_Click);
            // 
            // Ouvrirfichier
            // 
            this.Ouvrirfichier.BackColor = System.Drawing.SystemColors.Control;
            this.Ouvrirfichier.Enabled = false;
            this.Ouvrirfichier.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Ouvrirfichier.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Ouvrirfichier.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.Ouvrirfichier.Location = new System.Drawing.Point(9, 14);
            this.Ouvrirfichier.Name = "Ouvrirfichier";
            this.Ouvrirfichier.Size = new System.Drawing.Size(518, 27);
            this.Ouvrirfichier.TabIndex = 25;
            this.Ouvrirfichier.Text = "Recherche du fichier";
            this.Ouvrirfichier.UseVisualStyleBackColor = false;
            this.Ouvrirfichier.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label1.Location = new System.Drawing.Point(6, 50);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(97, 16);
            this.label1.TabIndex = 105;
            this.label1.Text = "Fichier source :";
            // 
            // adresse
            // 
            this.adresse.AcceptsReturn = true;
            this.adresse.Enabled = false;
            this.adresse.Location = new System.Drawing.Point(121, 47);
            this.adresse.Name = "adresse";
            this.adresse.ReadOnly = true;
            this.adresse.Size = new System.Drawing.Size(928, 20);
            this.adresse.TabIndex = 104;
            this.adresse.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // OFD1
            // 
            this.OFD1.FileName = "openFileDialog1";
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label3.Enabled = false;
            this.label3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label3.Location = new System.Drawing.Point(747, 129);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(332, 34);
            this.label3.TabIndex = 10;
            this.label3.Text = "par  Romu  pour  Steco Ind.";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label3.UseCompatibleTextRendering = true;
            this.label3.UseMnemonic = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(1084, 164);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.Groupe1);
            this.Controls.Add(this.Open);
            this.ForeColor = System.Drawing.SystemColors.Control;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.ShowIcon = false;
            this.Text = "Trouvatateur de .TAG v3.0";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Groupe1.ResumeLayout(false);
            this.Groupe1.PerformLayout();
            this.ResumeLayout(false);

    }

    private void FilePlot_Enter(object sender, EventArgs e)
    {
    }

    private delegate void UpdateProgessCallback(long BytesRead, long TotalBytes);

    public static class GlobalVariables
    {
      private static string filePath;

      public static string FilePath
      {
        get => Form1.GlobalVariables.filePath;
        set => Form1.GlobalVariables.filePath = value;
      }
    }

    public enum EndianType
    {
      BigEndian,
      LittleEndian,
    }

    public class EndianIO
    {
      private bool isfile = false;
      private bool isOpen = false;
      private Stream stream = (Stream) null;
      private string filepath = "";
      private Form1.EndianType endiantype = Form1.EndianType.LittleEndian;
      private Form1.EndianReader _in = (Form1.EndianReader) null;
      private Form1.EndianWriter _out = (Form1.EndianWriter) null;

      public bool Opened => this.isOpen;

      public bool Closed => !this.isOpen;

      public Form1.EndianReader In => this._in;

      public Form1.EndianWriter Out => this._out;

      public Stream Stream => this.stream;

      public EndianIO(string FilePath, Form1.EndianType EndianStyle)
      {
        this.endiantype = EndianStyle;
        this.filepath = FilePath;
        this.isfile = true;
      }

      public EndianIO(MemoryStream MemoryStream, Form1.EndianType EndianStyle)
      {
        this.endiantype = EndianStyle;
        this.stream = (Stream) MemoryStream;
        this.isfile = false;
      }

      public EndianIO(Stream Stream, Form1.EndianType EndianStyle)
      {
        this.endiantype = EndianStyle;
        this.stream = Stream;
        this.isfile = false;
      }

      public EndianIO(byte[] Buffer, Form1.EndianType EndianStyle)
      {
        this.endiantype = EndianStyle;
        this.stream = (Stream) new MemoryStream(Buffer);
        this.isfile = false;
      }

      public void Open()
      {
        if (this.isOpen)
          return;
        if (this.isfile)
          this.stream = (Stream) new FileStream(this.filepath, FileMode.OpenOrCreate, FileAccess.ReadWrite);
        this._in = new Form1.EndianReader(this.stream, this.endiantype);
        this._out = new Form1.EndianWriter(this.stream, this.endiantype);
        this.isOpen = true;
      }

      public void Close()
      {
        if (!this.isOpen)
          return;
        this.stream.Close();
        this._in.Close();
        this._out.Close();
        this.isOpen = false;
      }
    }

    public class EndianReader : BinaryReader
    {
      public Form1.EndianType endianstyle;

      public EndianReader(Stream stream, Form1.EndianType endianstyle)
        : base(stream)
      {
        this.endianstyle = endianstyle;
      }

      public override ushort ReadUInt16() => this.ReadUInt16(this.endianstyle);

      public ushort ReadUInt16(Form1.EndianType EndianType)
      {
        byte[] numArray = this.ReadBytes(2);
        if (EndianType == Form1.EndianType.BigEndian)
          Array.Reverse((Array) numArray);
        return BitConverter.ToUInt16(numArray, 0);
      }

      public override int ReadInt32() => this.ReadInt32(this.endianstyle);

      public int ReadInt32(Form1.EndianType EndianType)
      {
        byte[] numArray = this.ReadBytes(4);
        if (EndianType == Form1.EndianType.BigEndian)
          Array.Reverse((Array) numArray);
        return BitConverter.ToInt32(numArray, 0);
      }

      public override uint ReadUInt32() => this.ReadUInt32(this.endianstyle);

      public uint ReadUInt32(Form1.EndianType EndianType)
      {
        byte[] numArray = this.ReadBytes(4);
        if (EndianType == Form1.EndianType.BigEndian)
          Array.Reverse((Array) numArray);
        return BitConverter.ToUInt32(numArray, 0);
      }

      public override ulong ReadUInt64() => this.ReadUInt64(this.endianstyle);

      public ulong ReadUInt64(Form1.EndianType EndianType)
      {
        byte[] numArray = this.ReadBytes(8);
        if (EndianType == Form1.EndianType.BigEndian)
          Array.Reverse((Array) numArray);
        return BitConverter.ToUInt64(numArray, 0);
      }

      public override float ReadSingle() => this.ReadSingle(this.endianstyle);

      public float ReadSingle(Form1.EndianType EndianType)
      {
        byte[] numArray = this.ReadBytes(4);
        if (EndianType == Form1.EndianType.BigEndian)
          Array.Reverse((Array) numArray);
        return BitConverter.ToSingle(numArray, 0);
      }

      public override double ReadDouble() => this.ReadDouble(this.endianstyle);

      public double ReadDouble(Form1.EndianType EndianType)
      {
        byte[] numArray = this.ReadBytes(4);
        if (EndianType == Form1.EndianType.BigEndian)
          Array.Reverse((Array) numArray);
        return BitConverter.ToDouble(numArray, 0);
      }

      public string ReadAsciiString(int Length) => this.ReadAsciiString(Length, this.endianstyle);

      public string ReadAsciiString(int Length, Form1.EndianType EndianType)
      {
        string str = "";
        int num = 0;
        for (int index = 0; index < Length; ++index)
        {
          char ch = (char) this.ReadByte();
          ++num;
          if (ch > char.MinValue)
            str += ch.ToString();
          else
            break;
        }
        this.BaseStream.Seek((long) (Length - num), SeekOrigin.Current);
        return str;
      }

      public string ReadUnicodeString(int Length)
      {
        return this.ReadUnicodeString(Length, this.endianstyle);
      }

      public string ReadUnicodeString(int Length, Form1.EndianType EndianType)
      {
        string str = "";
        int num = 0;
        for (int index = 0; index < Length; ++index)
        {
          char ch = (char) this.ReadUInt16(EndianType);
          ++num;
          if (ch > char.MinValue)
            str += ch.ToString();
          else
            break;
        }
        this.BaseStream.Seek((long) ((Length - num) * 2), SeekOrigin.Current);
        return str;
      }
    }

    public class EndianWriter : BinaryWriter
    {
      private Form1.EndianType endianstyle;

      public EndianWriter(Stream stream, Form1.EndianType endianstyle)
        : base(stream)
      {
        this.endianstyle = endianstyle;
      }

      public override void Write(short value) => this.Write(value, this.endianstyle);

      public void Write(short value, Form1.EndianType EndianType)
      {
        byte[] bytes = BitConverter.GetBytes(value);
        if (EndianType == Form1.EndianType.BigEndian)
          Array.Reverse((Array) bytes);
        this.Write(bytes);
      }

      public override void Write(ushort value) => this.Write(value, this.endianstyle);

      public void Write(ushort value, Form1.EndianType EndianType)
      {
        byte[] bytes = BitConverter.GetBytes(value);
        if (EndianType == Form1.EndianType.BigEndian)
          Array.Reverse((Array) bytes);
        this.Write(bytes);
      }

      public override void Write(int value) => this.Write(value, this.endianstyle);

      public void Write(int value, Form1.EndianType EndianType)
      {
        byte[] bytes = BitConverter.GetBytes(value);
        if (EndianType == Form1.EndianType.BigEndian)
          Array.Reverse((Array) bytes);
        this.Write(bytes);
      }

      public override void Write(uint value) => this.Write(value, this.endianstyle);

      public void Write(uint value, Form1.EndianType EndianType)
      {
        byte[] bytes = BitConverter.GetBytes(value);
        if (EndianType == Form1.EndianType.BigEndian)
          Array.Reverse((Array) bytes);
        this.Write(bytes);
      }

      public override void Write(long value) => this.Write(value, this.endianstyle);

      public void Write(long value, Form1.EndianType EndianType)
      {
        byte[] bytes = BitConverter.GetBytes(value);
        if (EndianType == Form1.EndianType.BigEndian)
          Array.Reverse((Array) bytes);
        this.Write(bytes);
      }

      public override void Write(ulong value) => this.Write(value, this.endianstyle);

      public void Write(ulong value, Form1.EndianType EndianType)
      {
        byte[] bytes = BitConverter.GetBytes(value);
        if (EndianType == Form1.EndianType.BigEndian)
          Array.Reverse((Array) bytes);
        this.Write(bytes);
      }

      public override void Write(float value) => this.Write(value, this.endianstyle);

      public void Write(float value, Form1.EndianType EndianType)
      {
        byte[] bytes = BitConverter.GetBytes(value);
        if (EndianType == Form1.EndianType.BigEndian)
          Array.Reverse((Array) bytes);
        this.Write(bytes);
      }

      public override void Write(double value) => this.Write(value, this.endianstyle);

      public void Write(double value, Form1.EndianType EndianType)
      {
        byte[] bytes = BitConverter.GetBytes(value);
        if (EndianType == Form1.EndianType.BigEndian)
          Array.Reverse((Array) bytes);
        this.Write(bytes);
      }

      public void WriteAsciiString(string String, int Length)
      {
        this.WriteAsciiString(String, Length, this.endianstyle);
      }

      public void WriteAsciiString(string String, int Length, Form1.EndianType EndianType)
      {
        int length1 = String.Length;
        for (int index = 0; index < length1 && index <= Length; ++index)
          this.Write((byte) String[index]);
        int length2 = Length - length1;
        if (length2 <= 0)
          return;
        this.Write(new byte[length2]);
      }

      public void WriteUnicodeString(string String, int Length)
      {
        this.WriteUnicodeString(String, Length, this.endianstyle);
      }

      public void WriteUnicodeString(string String, int Length, Form1.EndianType EndianType)
      {
        int length1 = String.Length;
        for (int index = 0; index < length1 && index <= Length; ++index)
          this.Write((ushort) String[index], EndianType);
        int length2 = (Length - length1) * 2;
        if (length2 <= 0)
          return;
        this.Write(new byte[length2]);
      }
    }

    public class conversions
    {
      public static string HexToAscii(byte[] hex)
      {
        string ascii = "";
        for (int index = 0; index < hex.Length; ++index)
        {
          string str = hex[index].ToString("X");
          if (str.Length == 1)
            str = "0" + str;
          ascii += str;
        }
        return ascii;
      }

      public static byte[] AsciiToHex(string ascii)
      {
        byte[] hex = new byte[ascii.Length / 2];
        for (int index = 0; index < ascii.Length / 2; ++index)
        {
          byte num = byte.Parse(ascii.Substring(index * 2, 2), NumberStyles.HexNumber);
          hex[index] = num;
        }
        return hex;
      }
    }
  }
}
