# Virtual Geotuner

> **Eliminate late-game Geotuner micromanagement in Oxygen Not Included while strictly preserving vanilla balance.**  
> *Oxygen Not Included'da oyun sonu Geotuner mikro yönetimini ortadan kaldırırken oyunun standart (vanilla) dengesini eksiksiz korur.*

[![Game Version](https://img.shields.io/badge/ONI_Build-U60_(764961)-blue.svg)](https://store.steampowered.com/app/457140/Oxygen_Not_Included/)
[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)
[![Framework](https://img.shields.io/badge/.NET_Framework-4.7.1-purple.svg)]()

---

## Overview / Genel Bakış

**[EN]** Tuning multiple geysers in late-game colonies requires building dozens of physical Geotuners, running heavy power grids, and maintaining endless supply chains of Bleach Stone or Abyssalite. **Virtual Geotuner** integrates virtual tuning controls directly into the geyser's side panel once it has been analyzed by a researcher—keeping vanilla progression intact without the physical clutter.

**[TR]** İleri aşama kolonilerde birden fazla gayzeri güçlendirmek için onlarca fiziksel Geotuner inşa etmek, güç hatları çekmek ve sürekli hammadde tedarik zinciri kurmak ciddi bir mikro yönetim yükü oluşturur. **Virtual Geotuner**, araştırmacılar tarafından analiz edilen gayzerlerin detay paneline doğrudan sanal seviye butonları ekleyerek fiziksel karmaşayı ortadan kaldırır ve standart oyun dengesini bozmaz.

---

## Key Features / Temel Özellikler

* **Research-Gated Progression / Araştırma Şartı:**  
  Virtual tuning buttons remain hidden until a Field Researcher completes analyzing the geyser (`Studyable.Studied`).  
  *Sanal ayar butonları, bir araştırmacı gayzer analizini tamamlayana kadar gizli kalır.*

* **Native UI Integration / Doğal Arayüz Entegrasyonu:**  
  Adds clean `+` and `-` buttons directly beneath the Priority controls (`ISidescreenButtonControl`) in the geyser's details screen.  
  *Gayzer detay ekranındaki Öncelik (Priority) kontrollerinin hemen altına `+` ve `-` butonları ekler.*

* **Strict Vanilla Cap (Max 5x) / Vanilla Denge Sınırı:**  
  Enforces the game's hard limit of 5 total geotunings per geyser (`Geyser.MAX_GEOTUNED = 5`). Physical Geotuners and virtual levels share this cap; connecting a physical Geotuner automatically adjusts virtual levels if needed.  
  *Gayzer başına maksimum 5 toplam geotuning sınırını korur. Fiziksel Geotuner'lar ve sanal seviyeler bu sınırı ortak kullanır.*

* **Authentic Yield & Temperature Math / Birebir Vanilla Hesaplama:**  
  Reads the exact per-geyser emission mass and temperature modifiers directly from the game's `GeoTunerConfig` definitions.  
  *Her gayzer türü için sıcaklık ve kütle artış çarpanlarını doğrudan oyunun kendi `GeoTunerConfig` tablosundan okur.*

* **Full Save & Load Persistence / Tam Kayıt Desteği:**  
  Uses Klei's native `[KSerialization.Serialize]` pipeline so virtual tuning levels persist reliably across saves and reloads.  
  *Oyunun kendi serileştirme sistemini kullanarak ayarladığınız seviyeleri kayıt dosyalarında sorunsuz saklar.*

---

## Installation / Kurulum

### Option 1: Steam Workshop (Recommended / Önerilen)
1. Subscribe to **Virtual Geotuner** on the Steam Workshop.
2. Launch **Oxygen Not Included**, open the **Mods** menu, and enable **Virtual Geotuner**.
3. Restart the game when prompted.

### Option 2: Building from Source / Kaynak Koddan Derleme
1. Clone this repository:
   ```bash
   git clone [https://github.com/Enes-Clk/VirtualGeotuner.git](https://github.com/Enes-Clk/VirtualGeotuner.git)
