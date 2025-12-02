using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO.Ports;
using System.IO;

namespace ProyectoHM2024
{
    public partial class Form1 : Form
    {
        // Colores personalizados
        private Color myRed = Color.FromArgb(255, 85, 121);
        private Color myGreen = Color.FromArgb(46, 183, 130);
        private Color myBlue = Color.FromArgb(39, 152, 248);
        private Color myYellow = Color.FromArgb(250, 210, 100);
        private Color myPurple = Color.FromArgb(147, 112, 219);

        // Controles
        private Panel panelTitulo;
        private Label labelTitulo;
        private Button btnMinimize;
        private Button btnClose;

        private Panel panelIntegrantes;
        private PictureBox pictureBoxIntegrantes;
        private Label labelIntegrantes;
        private Label labelAdmin;

        private Panel panelComunicacion;
        private Label labelComPort;
        private ComboBox comboBoxPortSelection;
        private Label labelBaudRate;
        private ComboBox comboBoxBaudRate;
        private Button buttonConnect;
        private Button buttonRefresh;

        private Panel panelControlDigital;
        private Label labelControlDigital;
        private Button buttonRed;
        private Button buttonYellow;
        private Button buttonBlue;
        private Button buttonGreen;

        private Panel panelLogo;
        private PictureBox pictureBoxLogo;

        private Panel panelProyecto;
        private Label labelProyecto;
        private Panel panelGrafico;
        private Label labelGrafico;

        private Panel panelLCD;
        private Label labelLCD;
        private TextBox textBoxLine1;
        private TextBox textBoxLine2;
        private Button buttonPrintLCD;
        private Button buttonEraseLCD;

        private Panel panelPWM;
        private Label labelPWM;
        private TrackBar trackBarPWM;
        private Label labelPWMValue;

        private Panel panelReloj;
        private Label labelClockRealTime;

        // NUEVO: Panel para Sensores
        private Panel panelSensores;
        private Label labelSensores;
        private Button buttonActivarSensores;
        private Label labelEstadoSensores;
        private Label labelSensor1;
        private Label labelSensor2;

        private System.Windows.Forms.Timer timer1;
        private SerialPort serialPortObject;

        // NUEVO: Variables para sensores
        private bool sensoresActivados = false;
        private string estadoSensor1 = "Desconectado";
        private string estadoSensor2 = "Desconectado";

        public Form1()
        {
            InitializeComponent();
            CreateControls();
            LoadLogo();
            LoadProfilePicture();
        }

        private void LoadLogo()
        {
            try
            {
                string[] possiblePaths = {
                    "logo.png",
                    Path.Combine(Application.StartupPath, "logo.png"),
                    Path.Combine(Directory.GetCurrentDirectory(), "logo.png"),
                    Path.Combine(Environment.CurrentDirectory, "logo.png")
                };

                string logoPath = null;
                foreach (string path in possiblePaths)
                {
                    if (File.Exists(path))
                    {
                        logoPath = path;
                        break;
                    }
                }

                if (logoPath != null)
                {
                    Image logoImage = Image.FromFile(logoPath);
                    pictureBoxLogo.Image = logoImage;
                    pictureBoxLogo.SizeMode = PictureBoxSizeMode.Zoom;
                    pictureBoxLogo.BackColor = Color.Transparent;
                }
                else
                {
                    pictureBoxLogo.BackColor = Color.LightGray;
                    using (Graphics g = pictureBoxLogo.CreateGraphics())
                    {
                        g.DrawString("Logo no encontrado",
                                   new Font("Arial", 8),
                                   Brushes.Black,
                                   new PointF(10, 40));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el logo: " + ex.Message);
            }
        }

        private void LoadProfilePicture()
        {
            try
            {
                string[] possibleFileNames = {
                    "pfp.png", "pfp.jpg", "pfp.jpeg", "pfp.bmp", "pfp.gif",
                    "profile.png", "profile.jpg", "profile.jpeg", "profile.bmp", "profile.gif"
                };

                string[] possiblePaths = {
                    Application.StartupPath,
                    Directory.GetCurrentDirectory(),
                    Environment.CurrentDirectory
                };

                string pfpPath = null;

                foreach (string path in possiblePaths)
                {
                    foreach (string fileName in possibleFileNames)
                    {
                        string fullPath = Path.Combine(path, fileName);
                        if (File.Exists(fullPath))
                        {
                            pfpPath = fullPath;
                            break;
                        }
                    }
                    if (pfpPath != null) break;
                }

                if (pfpPath != null)
                {
                    Image pfpImage = Image.FromFile(pfpPath);
                    pictureBoxIntegrantes.Image = pfpImage;
                    pictureBoxIntegrantes.SizeMode = PictureBoxSizeMode.Zoom;
                    pictureBoxIntegrantes.BackColor = Color.Transparent;
                    MakePictureBoxCircular(pictureBoxIntegrantes);
                }
                else
                {
                    pictureBoxIntegrantes.BackColor = Color.LightGray;
                    using (Graphics g = pictureBoxIntegrantes.CreateGraphics())
                    {
                        g.DrawString("Sin foto",
                                   new Font("Arial", 7),
                                   Brushes.Black,
                                   new PointF(15, 25));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar la foto de perfil: " + ex.Message);
            }
        }

        private void MakePictureBoxCircular(PictureBox pictureBox)
        {
            try
            {
                System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
                path.AddEllipse(0, 0, pictureBox.Width - 1, pictureBox.Height - 1);
                pictureBox.Region = new Region(path);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al hacer circular el PictureBox: " + ex.Message);
            }
        }

        private void CreateControls()
        {
            // Configuración básica del formulario
            this.Size = new Size(1000, 700); // Aumenté la altura para los sensores
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Proyecto Final HMI";

            // Panel Título
            panelTitulo = new Panel();
            panelTitulo.BackColor = myBlue;
            panelTitulo.Size = new Size(960, 40);
            panelTitulo.Location = new Point(20, 10);

            labelTitulo = new Label();
            labelTitulo.Text = "Proyecto Final HMI - C#";
            labelTitulo.Font = new Font("Microsoft Sans Serif", 14, FontStyle.Bold);
            labelTitulo.ForeColor = Color.White;
            labelTitulo.AutoSize = true;
            labelTitulo.Location = new Point(10, 8);

            // Botón Minimizar
            btnMinimize = new Button();
            btnMinimize.Text = "_";
            btnMinimize.Size = new Size(30, 25);
            btnMinimize.Location = new Point(panelTitulo.Width - 60, 8);
            btnMinimize.BackColor = Color.FromArgb(100, 100, 100);
            btnMinimize.FlatStyle = FlatStyle.Flat;
            btnMinimize.Font = new Font("Microsoft Sans Serif", 12, FontStyle.Bold);
            btnMinimize.ForeColor = Color.White;
            btnMinimize.FlatAppearance.BorderSize = 0;
            btnMinimize.Click += btnMinimize_Click;

            // Botón Cerrar
            btnClose = new Button();
            btnClose.Text = "X";
            btnClose.Size = new Size(30, 25);
            btnClose.Location = new Point(panelTitulo.Width - 30, 8);
            btnClose.BackColor = Color.FromArgb(200, 0, 0);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Microsoft Sans Serif", 10, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += btnClose_Click;

            // Panel Integrantes (Panel 1)
            panelIntegrantes = new Panel();
            panelIntegrantes.BackColor = Color.FromArgb(240, 240, 240);
            panelIntegrantes.BorderStyle = BorderStyle.FixedSingle;
            panelIntegrantes.Size = new Size(180, 120);
            panelIntegrantes.Location = new Point(20, 60);

            pictureBoxIntegrantes = new PictureBox();
            pictureBoxIntegrantes.Size = new Size(60, 60);
            pictureBoxIntegrantes.Location = new Point(60, 10);
            pictureBoxIntegrantes.BackColor = Color.LightGray;
            pictureBoxIntegrantes.SizeMode = PictureBoxSizeMode.Zoom;

            labelIntegrantes = new Label();
            labelIntegrantes.Text = "Ruthis Calcaneo";
            labelIntegrantes.Font = new Font("Microsoft Sans Serif", 9, FontStyle.Bold);
            labelIntegrantes.AutoSize = true;
            labelIntegrantes.Location = new Point(40, 75);

            labelAdmin = new Label();
            labelAdmin.Text = "Admin";
            labelAdmin.Font = new Font("Microsoft Sans Serif", 8);
            labelAdmin.ForeColor = Color.Gray;
            labelAdmin.AutoSize = true;
            labelAdmin.Location = new Point(70, 95);

            // Panel Comunicación (Panel 2)
            panelComunicacion = new Panel();
            panelComunicacion.BackColor = Color.FromArgb(240, 240, 240);
            panelComunicacion.BorderStyle = BorderStyle.FixedSingle;
            panelComunicacion.Size = new Size(200, 120);
            panelComunicacion.Location = new Point(210, 60);

            labelComPort = new Label();
            labelComPort.Text = "Communication Port:";
            labelComPort.Font = new Font("Microsoft Sans Serif", 8, FontStyle.Bold);
            labelComPort.AutoSize = true;
            labelComPort.Location = new Point(10, 15);

            comboBoxPortSelection = new ComboBox();
            comboBoxPortSelection.Size = new Size(120, 21);
            comboBoxPortSelection.Location = new Point(130, 13);
            comboBoxPortSelection.Font = new Font("Microsoft Sans Serif", 8);
            comboBoxPortSelection.DropDownStyle = ComboBoxStyle.DropDownList;

            labelBaudRate = new Label();
            labelBaudRate.Text = "Baud Rate:";
            labelBaudRate.Font = new Font("Microsoft Sans Serif", 8, FontStyle.Bold);
            labelBaudRate.AutoSize = true;
            labelBaudRate.Location = new Point(10, 45);

            comboBoxBaudRate = new ComboBox();
            comboBoxBaudRate.Size = new Size(120, 21);
            comboBoxBaudRate.Location = new Point(130, 43);
            comboBoxBaudRate.Font = new Font("Microsoft Sans Serif", 8);
            comboBoxBaudRate.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxBaudRate.Items.AddRange(new object[] { "9600", "38400", "57600", "115200", "250000" });

            buttonConnect = new Button();
            buttonConnect.Text = "Connect";
            buttonConnect.Size = new Size(80, 25);
            buttonConnect.Location = new Point(20, 80);
            buttonConnect.BackColor = myGreen;
            buttonConnect.FlatStyle = FlatStyle.Flat;
            buttonConnect.Font = new Font("Microsoft Sans Serif", 8, FontStyle.Bold);
            buttonConnect.ForeColor = Color.White;
            buttonConnect.Click += buttonConnect_Click;

            buttonRefresh = new Button();
            buttonRefresh.Text = "Refresh Ports";
            buttonRefresh.Size = new Size(80, 25);
            buttonRefresh.Location = new Point(110, 80);
            buttonRefresh.BackColor = myBlue;
            buttonRefresh.FlatStyle = FlatStyle.Flat;
            buttonRefresh.Font = new Font("Microsoft Sans Serif", 8, FontStyle.Bold);
            buttonRefresh.ForeColor = Color.White;
            buttonRefresh.Click += buttonRefresh_Click;

            // Panel Control Digital (Panel 3)
            panelControlDigital = new Panel();
            panelControlDigital.BackColor = Color.FromArgb(240, 240, 240);
            panelControlDigital.BorderStyle = BorderStyle.FixedSingle;
            panelControlDigital.Size = new Size(200, 120);
            panelControlDigital.Location = new Point(420, 60);

            labelControlDigital = new Label();
            labelControlDigital.Text = "Digital Control";
            labelControlDigital.Font = new Font("Microsoft Sans Serif", 10, FontStyle.Bold);
            labelControlDigital.AutoSize = true;
            labelControlDigital.Location = new Point(60, 10);

            buttonRed = new Button();
            buttonRed.Text = "On";
            buttonRed.Size = new Size(40, 30);
            buttonRed.Location = new Point(20, 40);
            buttonRed.BackColor = Color.Maroon;
            buttonRed.FlatStyle = FlatStyle.Flat;
            buttonRed.Font = new Font("Microsoft Sans Serif", 8, FontStyle.Bold);
            buttonRed.ForeColor = Color.White;
            buttonRed.Click += buttonRed_Click;

            buttonYellow = new Button();
            buttonYellow.Text = "On";
            buttonYellow.Size = new Size(40, 30);
            buttonYellow.Location = new Point(70, 40);
            buttonYellow.BackColor = Color.FromArgb(192, 192, 0);
            buttonYellow.FlatStyle = FlatStyle.Flat;
            buttonYellow.Font = new Font("Microsoft Sans Serif", 8, FontStyle.Bold);
            buttonYellow.ForeColor = Color.White;
            buttonYellow.Click += buttonYellow_Click;

            buttonBlue = new Button();
            buttonBlue.Text = "On";
            buttonBlue.Size = new Size(40, 30);
            buttonBlue.Location = new Point(120, 40);
            buttonBlue.BackColor = Color.FromArgb(15, 85, 142);
            buttonBlue.FlatStyle = FlatStyle.Flat;
            buttonBlue.Font = new Font("Microsoft Sans Serif", 8, FontStyle.Bold);
            buttonBlue.ForeColor = Color.White;
            buttonBlue.Click += buttonBlue_Click;

            buttonGreen = new Button();
            buttonGreen.Text = "On";
            buttonGreen.Size = new Size(40, 30);
            buttonGreen.Location = new Point(170, 40);
            buttonGreen.BackColor = Color.DarkGreen;
            buttonGreen.FlatStyle = FlatStyle.Flat;
            buttonGreen.Font = new Font("Microsoft Sans Serif", 8, FontStyle.Bold);
            buttonGreen.ForeColor = Color.White;
            buttonGreen.Click += buttonGreen_Click;

            // Panel Logo (Panel 4)
            panelLogo = new Panel();
            panelLogo.BackColor = Color.FromArgb(240, 240, 240);
            panelLogo.BorderStyle = BorderStyle.FixedSingle;
            panelLogo.Size = new Size(180, 150);
            panelLogo.Location = new Point(20, 190);

            pictureBoxLogo = new PictureBox();
            pictureBoxLogo.Size = new Size(140, 100);
            pictureBoxLogo.Location = new Point(20, 25);
            pictureBoxLogo.BackColor = Color.LightGray;
            pictureBoxLogo.SizeMode = PictureBoxSizeMode.Zoom;

            // Panel Proyecto (Panel 5)
            panelProyecto = new Panel();
            panelProyecto.BackColor = Color.FromArgb(240, 240, 240);
            panelProyecto.BorderStyle = BorderStyle.FixedSingle;
            panelProyecto.Size = new Size(300, 150);
            panelProyecto.Location = new Point(210, 190);

            labelProyecto = new Label();
            labelProyecto.Text = "Project Control Panel";
            labelProyecto.Font = new Font("Microsoft Sans Serif", 10, FontStyle.Bold);
            labelProyecto.AutoSize = true;
            labelProyecto.Location = new Point(80, 10);

            panelGrafico = new Panel();
            panelGrafico.BackColor = Color.White;
            panelGrafico.BorderStyle = BorderStyle.FixedSingle;
            panelGrafico.Size = new Size(280, 100);
            panelGrafico.Location = new Point(10, 35);

            labelGrafico = new Label();
            labelGrafico.Text = "100\n 80\n 60\n 40\n 20\n  0\n  1  2  3  4  5  6";
            labelGrafico.Font = new Font("Courier New", 9);
            labelGrafico.Location = new Point(10, 10);
            labelGrafico.AutoSize = true;

            // Panel LCD Control (Panel 6)
            panelLCD = new Panel();
            panelLCD.BackColor = Color.FromArgb(240, 240, 240);
            panelLCD.BorderStyle = BorderStyle.FixedSingle;
            panelLCD.Size = new Size(180, 150);
            panelLCD.Location = new Point(520, 190);

            labelLCD = new Label();
            labelLCD.Text = "LCD Control";
            labelLCD.Font = new Font("Microsoft Sans Serif", 10, FontStyle.Bold);
            labelLCD.AutoSize = true;
            labelLCD.Location = new Point(50, 10);

            textBoxLine1 = new TextBox();
            textBoxLine1.Text = "Line 1";
            textBoxLine1.Size = new Size(140, 20);
            textBoxLine1.Location = new Point(20, 35);
            textBoxLine1.Font = new Font("Microsoft Sans Serif", 8);

            textBoxLine2 = new TextBox();
            textBoxLine2.Text = "Line 2";
            textBoxLine2.Size = new Size(140, 20);
            textBoxLine2.Location = new Point(20, 60);
            textBoxLine2.Font = new Font("Microsoft Sans Serif", 8);

            buttonPrintLCD = new Button();
            buttonPrintLCD.Text = "Print";
            buttonPrintLCD.Size = new Size(60, 25);
            buttonPrintLCD.Location = new Point(20, 90);
            buttonPrintLCD.BackColor = myGreen;
            buttonPrintLCD.FlatStyle = FlatStyle.Flat;
            buttonPrintLCD.Font = new Font("Microsoft Sans Serif", 8);
            buttonPrintLCD.ForeColor = Color.White;
            buttonPrintLCD.Click += buttonPrintLCD_Click;

            buttonEraseLCD = new Button();
            buttonEraseLCD.Text = "Erase";
            buttonEraseLCD.Size = new Size(60, 25);
            buttonEraseLCD.Location = new Point(90, 90);
            buttonEraseLCD.BackColor = myRed;
            buttonEraseLCD.FlatStyle = FlatStyle.Flat;
            buttonEraseLCD.Font = new Font("Microsoft Sans Serif", 8);
            buttonEraseLCD.ForeColor = Color.White;
            buttonEraseLCD.Click += buttonEraseLCD_Click;

            // Panel PWM Control (Panel 7)
            panelPWM = new Panel();
            panelPWM.BackColor = Color.FromArgb(240, 240, 240);
            panelPWM.BorderStyle = BorderStyle.FixedSingle;
            panelPWM.Size = new Size(180, 150);
            panelPWM.Location = new Point(710, 190);

            labelPWM = new Label();
            labelPWM.Text = "PWM Control";
            labelPWM.Font = new Font("Microsoft Sans Serif", 10, FontStyle.Bold);
            labelPWM.AutoSize = true;
            labelPWM.Location = new Point(50, 10);

            trackBarPWM = new TrackBar();
            trackBarPWM.Size = new Size(140, 45);
            trackBarPWM.Location = new Point(20, 40);
            trackBarPWM.Minimum = 0;
            trackBarPWM.Maximum = 100;
            trackBarPWM.Value = 50;
            trackBarPWM.TickFrequency = 10;
            trackBarPWM.ValueChanged += trackBarPWM_ValueChanged;

            labelPWMValue = new Label();
            labelPWMValue.Text = "50%";
            labelPWMValue.Font = new Font("Microsoft Sans Serif", 18, FontStyle.Bold);
            labelPWMValue.ForeColor = Color.Blue;
            labelPWMValue.AutoSize = false;
            labelPWMValue.Size = new Size(140, 40);
            labelPWMValue.TextAlign = ContentAlignment.MiddleCenter;
            labelPWMValue.Location = new Point(20, 85);

            // Panel Reloj (Panel 8)
            panelReloj = new Panel();
            panelReloj.BackColor = Color.FromArgb(240, 240, 240);
            panelReloj.BorderStyle = BorderStyle.FixedSingle;
            panelReloj.Size = new Size(180, 80);
            panelReloj.Location = new Point(710, 350);

            labelClockRealTime = new Label();
            labelClockRealTime.Text = DateTime.Now.ToString("HH:mm:ss");
            labelClockRealTime.Font = new Font("Microsoft Sans Serif", 16, FontStyle.Bold);
            labelClockRealTime.ForeColor = Color.Black;
            labelClockRealTime.AutoSize = false;
            labelClockRealTime.Size = new Size(160, 40);
            labelClockRealTime.TextAlign = ContentAlignment.MiddleCenter;
            labelClockRealTime.Location = new Point(10, 20);

            // NUEVO: Panel Sensores (Panel 9)
            panelSensores = new Panel();
            panelSensores.BackColor = Color.FromArgb(240, 240, 240);
            panelSensores.BorderStyle = BorderStyle.FixedSingle;
            panelSensores.Size = new Size(300, 120);
            panelSensores.Location = new Point(20, 350);

            labelSensores = new Label();
            labelSensores.Text = "Sensor Control";
            labelSensores.Font = new Font("Microsoft Sans Serif", 10, FontStyle.Bold);
            labelSensores.AutoSize = true;
            labelSensores.Location = new Point(100, 10);

            buttonActivarSensores = new Button();
            buttonActivarSensores.Text = "Activar Sensores";
            buttonActivarSensores.Size = new Size(120, 30);
            buttonActivarSensores.Location = new Point(90, 35);
            buttonActivarSensores.BackColor = myPurple;
            buttonActivarSensores.FlatStyle = FlatStyle.Flat;
            buttonActivarSensores.Font = new Font("Microsoft Sans Serif", 8, FontStyle.Bold);
            buttonActivarSensores.ForeColor = Color.White;
            buttonActivarSensores.Click += buttonActivarSensores_Click;

            labelEstadoSensores = new Label();
            labelEstadoSensores.Text = "Estado: INACTIVO";
            labelEstadoSensores.Font = new Font("Microsoft Sans Serif", 8, FontStyle.Bold);
            labelEstadoSensores.ForeColor = Color.Red;
            labelEstadoSensores.AutoSize = true;
            labelEstadoSensores.Location = new Point(110, 70);

            labelSensor1 = new Label();
            labelSensor1.Text = "Sensor 1: ---";
            labelSensor1.Font = new Font("Microsoft Sans Serif", 8);
            labelSensor1.AutoSize = true;
            labelSensor1.Location = new Point(20, 90);

            labelSensor2 = new Label();
            labelSensor2.Text = "Sensor 2: ---";
            labelSensor2.Font = new Font("Microsoft Sans Serif", 8);
            labelSensor2.AutoSize = true;
            labelSensor2.Location = new Point(150, 90);

            // Timer
            timer1 = new System.Windows.Forms.Timer();
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            timer1.Start();

            // Serial Port
            serialPortObject = new SerialPort();
            serialPortObject.Parity = Parity.None;
            serialPortObject.StopBits = StopBits.One;
            serialPortObject.DataBits = 8;
            serialPortObject.Handshake = Handshake.None;
            serialPortObject.ReadTimeout = 250;
            serialPortObject.WriteTimeout = 250;
            serialPortObject.DataReceived += serialPortObject_DataReceived;

            // Agregar controles a los paneles
            panelTitulo.Controls.Add(labelTitulo);
            panelTitulo.Controls.Add(btnMinimize);
            panelTitulo.Controls.Add(btnClose);

            panelIntegrantes.Controls.Add(pictureBoxIntegrantes);
            panelIntegrantes.Controls.Add(labelIntegrantes);
            panelIntegrantes.Controls.Add(labelAdmin);

            panelComunicacion.Controls.Add(labelComPort);
            panelComunicacion.Controls.Add(comboBoxPortSelection);
            panelComunicacion.Controls.Add(labelBaudRate);
            panelComunicacion.Controls.Add(comboBoxBaudRate);
            panelComunicacion.Controls.Add(buttonConnect);
            panelComunicacion.Controls.Add(buttonRefresh);

            panelControlDigital.Controls.Add(labelControlDigital);
            panelControlDigital.Controls.Add(buttonRed);
            panelControlDigital.Controls.Add(buttonYellow);
            panelControlDigital.Controls.Add(buttonBlue);
            panelControlDigital.Controls.Add(buttonGreen);

            panelLogo.Controls.Add(pictureBoxLogo);
            panelProyecto.Controls.Add(labelProyecto);
            panelProyecto.Controls.Add(panelGrafico);
            panelGrafico.Controls.Add(labelGrafico);
            panelLCD.Controls.Add(labelLCD);
            panelLCD.Controls.Add(textBoxLine1);
            panelLCD.Controls.Add(textBoxLine2);
            panelLCD.Controls.Add(buttonPrintLCD);
            panelLCD.Controls.Add(buttonEraseLCD);
            panelPWM.Controls.Add(labelPWM);
            panelPWM.Controls.Add(trackBarPWM);
            panelPWM.Controls.Add(labelPWMValue);
            panelReloj.Controls.Add(labelClockRealTime);
            panelSensores.Controls.Add(labelSensores);
            panelSensores.Controls.Add(buttonActivarSensores);
            panelSensores.Controls.Add(labelEstadoSensores);
            panelSensores.Controls.Add(labelSensor1);
            panelSensores.Controls.Add(labelSensor2);

            // Agregar paneles al formulario
            this.Controls.Add(panelTitulo);
            this.Controls.Add(panelIntegrantes);
            this.Controls.Add(panelComunicacion);
            this.Controls.Add(panelControlDigital);
            this.Controls.Add(panelLogo);
            this.Controls.Add(panelProyecto);
            this.Controls.Add(panelLCD);
            this.Controls.Add(panelPWM);
            this.Controls.Add(panelReloj);
            this.Controls.Add(panelSensores);

            // Cargar puertos disponibles
            LoadAvailablePorts();
        }

        // NUEVO: Evento para recibir datos del Arduino
        private void serialPortObject_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            if (!sensoresActivados) return;

            try
            {
                string data = serialPortObject.ReadLine();
                this.Invoke(new Action(() =>
                {
                    ProcesarDatosSensores(data);
                }));
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error leyendo datos: " + ex.Message);
            }
        }

        // NUEVO: Procesar datos de sensores
        private void ProcesarDatosSensores(string data)
        {
            if (data.Contains("SENSORES"))
            {
                // Ejemplo: "SENSORES - Sensor1: ALERTA | Sensor2: Normal"
                if (data.Contains("Sensor1: ALERTA"))
                {
                    estadoSensor1 = "ALERTA 🔴";
                    labelSensor1.ForeColor = Color.Red;
                }
                else if (data.Contains("Sensor1: Normal"))
                {
                    estadoSensor1 = "Normal ✅";
                    labelSensor1.ForeColor = Color.Green;
                }

                if (data.Contains("Sensor2: ALERTA"))
                {
                    estadoSensor2 = "ALERTA 🔴";
                    labelSensor2.ForeColor = Color.Red;
                }
                else if (data.Contains("Sensor2: Normal"))
                {
                    estadoSensor2 = "Normal ✅";
                    labelSensor2.ForeColor = Color.Green;
                }

                labelSensor1.Text = "Sensor 1: " + estadoSensor1;
                labelSensor2.Text = "Sensor 2: " + estadoSensor2;
            }
        }

        // NUEVO: Botón para activar/desactivar sensores
        private void buttonActivarSensores_Click(object sender, EventArgs e)
        {
            if (!serialPortObject.IsOpen)
            {
                MessageBox.Show("Primero conecta el puerto serial");
                return;
            }

            sensoresActivados = !sensoresActivados;

            if (sensoresActivados)
            {
                buttonActivarSensores.Text = "Desactivar Sensores";
                buttonActivarSensores.BackColor = myRed;
                labelEstadoSensores.Text = "Estado: ACTIVO";
                labelEstadoSensores.ForeColor = Color.Green;
                labelSensor1.Text = "Sensor 1: Esperando datos...";
                labelSensor2.Text = "Sensor 2: Esperando datos...";
            }
            else
            {
                buttonActivarSensores.Text = "Activar Sensores";
                buttonActivarSensores.BackColor = myPurple;
                labelEstadoSensores.Text = "Estado: INACTIVO";
                labelEstadoSensores.ForeColor = Color.Red;
                labelSensor1.Text = "Sensor 1: ---";
                labelSensor2.Text = "Sensor 2: ---";
            }
        }

        // Los demás métodos se mantienen igual...
        private void LoadAvailablePorts()
        {
            try
            {
                string[] ports = SerialPort.GetPortNames();
                comboBoxPortSelection.Items.Clear();
                foreach (string port in ports)
                {
                    comboBoxPortSelection.Items.Add(port);
                }
                if (ports.Length > 0)
                    comboBoxPortSelection.SelectedIndex = 0;

                if (comboBoxBaudRate.Items.Count > 0)
                    comboBoxBaudRate.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading ports: " + ex.Message);
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            labelClockRealTime.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonConnect_Click(object sender, EventArgs e)
        {
            try
            {
                if (!serialPortObject.IsOpen)
                {
                    serialPortObject.PortName = comboBoxPortSelection.Text;
                    serialPortObject.BaudRate = int.Parse(comboBoxBaudRate.Text);
                    serialPortObject.Open();

                    buttonConnect.Text = "Disconnect";
                    buttonConnect.BackColor = myRed;
                }
                else
                {
                    serialPortObject.Close();
                    buttonConnect.Text = "Connect";
                    buttonConnect.BackColor = myGreen;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void buttonRefresh_Click(object sender, EventArgs e)
        {
            LoadAvailablePorts();
        }

        private void buttonRed_Click(object sender, EventArgs e)
        {
            ToggleLed(buttonRed, "R", Color.Maroon, myRed);
        }

        private void buttonYellow_Click(object sender, EventArgs e)
        {
            ToggleLed(buttonYellow, "Y", Color.FromArgb(192, 192, 0), myYellow);
        }

        private void buttonBlue_Click(object sender, EventArgs e)
        {
            ToggleLed(buttonBlue, "B", Color.FromArgb(15, 85, 142), myBlue);
        }

        private void buttonGreen_Click(object sender, EventArgs e)
        {
            ToggleLed(buttonGreen, "G", Color.DarkGreen, myGreen);
        }

        private void ToggleLed(Button button, string ledCode, Color offColor, Color onColor)
        {
            if (serialPortObject.IsOpen)
            {
                if (button.Text == "On")
                {
                    button.Text = "Off";
                    button.BackColor = onColor; int v = 1;
                    serialPortObject.WriteLine("$" + ledCode + "on");
                }
                else
                {
                    button.Text = "On";
                    button.BackColor = offColor;
                    serialPortObject.WriteLine("$" + ledCode + "off");
                }
            }
            else
            {
                MessageBox.Show("Please connect to serial port first.");
            }
        }

        private void buttonPrintLCD_Click(object sender, EventArgs e)
        {
            if (serialPortObject.IsOpen)
            {
                string line1 = textBoxLine1.Text;
                string line2 = textBoxLine2.Text;
                serialPortObject.WriteLine("$LCD1:" + line1);
                serialPortObject.WriteLine("$LCD2:" + line2);
            }
        }

        private void buttonEraseLCD_Click(object sender, EventArgs e)
        {
            if (serialPortObject.IsOpen)
            {
                textBoxLine1.Text = "";
                textBoxLine2.Text = "";
                serialPortObject.WriteLine("$LCDCLR");
            }
        }

        private void trackBarPWM_ValueChanged(object sender, EventArgs e)
        {
            int pwmValue = trackBarPWM.Value;
            labelPWMValue.Text = pwmValue + "%";

            if (serialPortObject.IsOpen)
            {
                serialPortObject.WriteLine("$PWM:" + pwmValue);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Código que se ejecuta cuando se carga el formulario
        }
    }
}