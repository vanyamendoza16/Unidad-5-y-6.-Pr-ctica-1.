// Proyecto Final HMI - Control de LEDs PWM + Sensores de Nivel
// Puerto: COM4
// Baud Rate: 9600

// ======== CONFIGURACIÓN LEDs PWM ========
const int ledRojo = 3;      // PIN PWM ✅
const int ledAmarillo = 5;  // PIN PWM ✅
const int ledAzul = 6;      // PIN PWM ✅
const int ledVerde = 9;     // PIN PWM ✅

// Variables para el estado de brillo de los LEDs
int brilloRojo = 0;
int brilloAmarillo = 0;
int brilloAzul = 0;
int brilloVerde = 0;

// ======== CONFIGURACIÓN SENSORES ========
const int pinSensor = 2;     // Sensor 1 (NO usar pin 2 si ya está en uso)
const int pinLedSensor = 13; // LED integrado para sensor 1
const int pinSensor2 = 4;    // Sensor 2 (cambié de pin 3 a 4 para evitar conflicto)
const int pinLedSensor2 = 12;// LED para sensor 2

// Variables para sensores
unsigned long ultimaLectura = 0;
const unsigned long intervaloLectura = 500; // Leer cada 500ms

void setup() {
  // ======== SETUP LEDs PWM ========
  // Configurar pines PWM como salida
  pinMode(ledRojo, OUTPUT);
  pinMode(ledAmarillo, OUTPUT);
  pinMode(ledAzul, OUTPUT);
  pinMode(ledVerde, OUTPUT);
  
  // Apagar todos los LEDs al inicio
  analogWrite(ledRojo, 0);
  analogWrite(ledAmarillo, 0);
  analogWrite(ledAzul, 0);
  analogWrite(ledVerde, 0);
  
  // ======== SETUP SENSORES ========
  pinMode(pinSensor, INPUT_PULLUP);
  pinMode(pinLedSensor, OUTPUT);
  pinMode(pinSensor2, INPUT_PULLUP);
  pinMode(pinLedSensor2, OUTPUT);
  
  // ======== COMUNICACIÓN SERIAL ========
  Serial.begin(9600);
  Serial.println("🚀 Sistema HMI Arduino COMBINADO - Listo");
  Serial.println("💡 Comandos LEDs: $Ron, $Roff, $Yon, $Yoff, $Bon, $Boff, $Gon, $Goff");
  Serial.println("🎛️ Comando PWM: $PWM:0-100");
  Serial.println("📊 Sensores activos - Enviando datos cada 500ms");
}

void loop() {
  // ======== LECTURA DE COMANDOS SERIAL ========
  if (Serial.available() > 0) {
    String comando = Serial.readStringUntil('\n');
    comando.trim();
    
    Serial.print("📨 Comando recibido: ");
    Serial.println(comando);
    
    procesarComando(comando);
  }
  
  // ======== LECTURA DE SENSORES (cada 500ms) ========
  unsigned long tiempoActual = millis();
  if (tiempoActual - ultimaLectura >= intervaloLectura) {
    leerSensores();
    ultimaLectura = tiempoActual;
  }
}

void procesarComando(String cmd) {
  // Comandos para LED Rojo (PWM)
  if (cmd == "$Ron") {
    analogWrite(ledRojo, 255);
    brilloRojo = 100;
    Serial.println("🔴 LED Rojo: ENCENDIDO (100% brillo)");
  }
  else if (cmd == "$Roff") {
    analogWrite(ledRojo, 0);
    brilloRojo = 0;
    Serial.println("🔴 LED Rojo: APAGADO");
  }
  
  // Comandos para LED Amarillo (PWM)
  else if (cmd == "$Yon") {
    analogWrite(ledAmarillo, 255);
    brilloAmarillo = 100;
    Serial.println("🟡 LED Amarillo: ENCENDIDO (100% brillo)");
  }
  else if (cmd == "$Yoff") {
    analogWrite(ledAmarillo, 0);
    brilloAmarillo = 0;
    Serial.println("🟡 LED Amarillo: APAGADO");
  }
  
  // Comandos para LED Azul (PWM)
  else if (cmd == "$Bon") {
    analogWrite(ledAzul, 255);
    brilloAzul = 100;
    Serial.println("🔵 LED Azul: ENCENDIDO (100% brillo)");
  }
  else if (cmd == "$Boff") {
    analogWrite(ledAzul, 0);
    brilloAzul = 0;
    Serial.println("🔵 LED Azul: APAGADO");
  }
  
  // Comandos para LED Verde (PWM)
  else if (cmd == "$Gon") {
    analogWrite(ledVerde, 255);
    brilloVerde = 100;
    Serial.println("🟢 LED Verde: ENCENDIDO (100% brillo)");
  }
  else if (cmd == "$Goff") {
    analogWrite(ledVerde, 0);
    brilloVerde = 0;
    Serial.println("🟢 LED Verde: APAGADO");
  }
  
  // Comando PWM GENERAL
  else if (cmd.startsWith("$PWM:")) {
    int valorPWM = cmd.substring(5).toInt();
    int valorAnalogico = map(valorPWM, 0, 100, 0, 255);
    
    analogWrite(ledRojo, valorAnalogico);
    analogWrite(ledAmarillo, valorAnalogico);
    analogWrite(ledAzul, valorAnalogico);
    analogWrite(ledVerde, valorAnalogico);
    
    brilloRojo = brilloAmarillo = brilloAzul = brilloVerde = valorPWM;
    
    Serial.print("🎛️ TODOS los LEDs PWM: ");
    Serial.print(valorPWM);
    Serial.println("%");
  }
  
  // Comandos especiales
  else if (cmd == "$ALLon") {
    analogWrite(ledRojo, 255);
    analogWrite(ledAmarillo, 255);
    analogWrite(ledAzul, 255);
    analogWrite(ledVerde, 255);
    brilloRojo = brilloAmarillo = brilloAzul = brilloVerde = 100;
    Serial.println("💡 Todos los LEDs: ENCENDIDOS (100% brillo)");
  }
  else if (cmd == "$ALLoff") {
    analogWrite(ledRojo, 0);
    analogWrite(ledAmarillo, 0);
    analogWrite(ledAzul, 0);
    analogWrite(ledVerde, 0);
    brilloRojo = brilloAmarillo = brilloAzul = brilloVerde = 0;
    Serial.println("💡 Todos los LEDs: APAGADOS");
  }
  else {
    Serial.println("❌ Comando no reconocido");
  }
}

void leerSensores() {
  // Leer estado de los sensores
  int estadoSensor1 = digitalRead(pinSensor);
  int estadoSensor2 = digitalRead(pinSensor2);
  
  // Controlar LEDs de sensores
  digitalWrite(pinLedSensor, (estadoSensor1 == LOW) ? HIGH : LOW);
  digitalWrite(pinLedSensor2, (estadoSensor2 == LOW) ? HIGH : LOW);
  
  // Enviar datos por serial
  Serial.print("📊 SENSORES - Sensor1: ");
  Serial.print((estadoSensor1 == LOW) ? "ALERTA" : "Normal");
  Serial.print(" | Sensor2: ");
  Serial.print((estadoSensor2 == LOW) ? "ALERTA" : "Normal");
  Serial.println();
}