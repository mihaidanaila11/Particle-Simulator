# Simulator de Particule - Algoritm Boids pe GPU

Proiect realizat pentru disciplina **Programarea Aplicatiilor de Simulare (2026)**, Facultatea de Matematica si Informatica, Universitatea din Bucuresti.

## Descriere Proiect
Aceasta aplicatie este un simulator de sisteme de particule care utilizeaza algoritmul de inteligenta artificiala **Boids** pentru a genera comportamente emergente. Proiectul este optimizat prin mutarea intregii logici de calcul pe placa video folosind **Compute Shaders**, permitand simularea a zeci de mii de entitati in timp real.

## Tehnologii Utilizate
* **Engine:** Unity 2022.3+ 
* **Limbaj:** C# (Manager) si HLSL (Compute Shader & Rendering Shader)
* **Randare:** Procedural GPU Instancing 

## Functionalitati Implementate

### Inteligenta Artificiala (AI)
* **Algoritmul Boids:** Implementarea celor trei reguli fundamentale: **Separation**, **Alignment** si **Cohesion**.
* **Comportament Emergent:** Particulele interactioneaza local pentru a forma structuri globale complexe, fara un control centralizat.
* **Target Seeking:** Functionalitate interactiva de atractie a roiului catre cursorul mouse-ului.

### Fizica si Simulare
* **Integrare Numerica:** Calculul acceleratiei, vitezei si pozitiei realizat cadru cu cadru direct pe GPU.
* **Screen Wrapping:** Sistem de gestionare a limitelor spatiului de simulare pentru mentinerea continuitatii pe planul 2D.
* **Jitter si Frecare:** Implementarea unor forte de perturbare aleatorie si frecare pentru un comportament fizic natural.

### Grafica Custom
* **Compute Shader:** Paralelizarea calculului fortelor pentru gestionarea unui numar masiv de particule.
* **Shader de Randare:** Colorare dinamica a particulelor in functie de magnitudinea vitezei (tranzitie intre culori custom).
* **GPU Instancing:** Randare eficienta a geometriilor (Quads) fara utilizarea obiectelor de tip GameObject.

## Instructiuni de Utilizare
1. **Lansare:** Rulati aplicatia in Unity Editor sau build-ul executabil.
2. **Interfata Grafica (UI):** Utilizati sliderele disponibile pentru a ajusta parametrii simularii in timp real:
    * **Separation:** Gradul de evitare a coliziunilor intre particule.
    * **Alignment:** Tendinta de a copia directia vecinilor.
    * **Cohesion:** Forta de atractie catre centrul grupului.
    * **Jitter:** Un impuls random pe particule
    * **Max speed:** Viteza maxima
3. **Interactiune:** Miscati mouse-ul in fereastra de simulare pentru a observa reactia roiului.

## Documentatie
Proiectul include un paper tehnic redactat in **LaTeX** care descrie fundamentele matematice, pipeline-ul de randare si rezultatele de performanta obtinute.

## Deadline-uri Respectate
* **Incarcare Proiect:** 14 Mai 2026.
* **Sustinere:** 16-17 Mai 2026.