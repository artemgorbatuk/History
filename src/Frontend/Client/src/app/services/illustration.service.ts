import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class IllustrationService {
  private illustrations: Map<string, string> = new Map();

  constructor() {
    this.initializeIllustrations();
  }

  private initializeIllustrations(): void {
    // Аутентичные иллюстрации для русских писателей
    this.illustrations.set('pushkin', this.createPushkinIllustration());
    this.illustrations.set('tolstoy', this.createTolstoyIllustration());
    this.illustrations.set('dostoevsky', this.createDostoevskyIllustration());
    this.illustrations.set('chekhov', this.createChekhovIllustration());
    this.illustrations.set('gogol', this.createGogolIllustration());
    this.illustrations.set('turgenev', this.createTurgenevIllustration());
    this.illustrations.set('lermontov', this.createLermontovIllustration());
    this.illustrations.set('gorky', this.createGorkyIllustration());
    this.illustrations.set('mayakovsky', this.createMayakovskyIllustration());
    this.illustrations.set('esenin', this.createEseninIllustration());
  }

  // Получить иллюстрацию по имени писателя
  getIllustration(authorName: string): string {
    const key = this.getAuthorKey(authorName);
    return this.illustrations.get(key) || this.createDefaultIllustration();
  }

  private getAuthorKey(authorName: string): string {
    const nameMap: { [key: string]: string } = {
      'Александр Сергеевич Пушкин': 'pushkin',
      'Лев Николаевич Толстой': 'tolstoy',
      'Фёдор Михайлович Достоевский': 'dostoevsky',
      'Антон Павлович Чехов': 'chekhov',
      'Николай Васильевич Гоголь': 'gogol',
      'Иван Сергеевич Тургенев': 'turgenev',
      'Михаил Юрьевич Лермонтов': 'lermontov',
      'Максим Горький': 'gorky',
      'Владимир Владимирович Маяковский': 'mayakovsky',
      'Сергей Александрович Есенин': 'esenin'
    };
    return nameMap[authorName] || 'default';
  }

  // Создание SVG иллюстраций в стиле русской классики
  private createPushkinIllustration(): string {
    return `
      <svg viewBox="0 0 200 200" xmlns="http://www.w3.org/2000/svg">
        <defs>
          <linearGradient id="pushkinGrad" x1="0%" y1="0%" x2="100%" y2="100%">
            <stop offset="0%" style="stop-color:#8B4513;stop-opacity:1" />
            <stop offset="100%" style="stop-color:#D2691E;stop-opacity:1" />
          </linearGradient>
        </defs>
        <!-- Перо -->
        <path d="M50 30 Q60 20 70 30 Q80 40 70 50 L60 60 Q50 50 50 30" fill="url(#pushkinGrad)"/>
        <!-- Чернильница -->
        <ellipse cx="80" cy="70" rx="15" ry="8" fill="#2F4F4F"/>
        <rect x="70" y="62" width="20" height="16" fill="#2F4F4F"/>
        <!-- Книга -->
        <rect x="30" y="80" width="40" height="50" fill="#8B4513" stroke="#654321" stroke-width="2"/>
        <line x1="35" y1="90" x2="60" y2="90" stroke="#654321" stroke-width="1"/>
        <line x1="35" y1="100" x2="55" y2="100" stroke="#654321" stroke-width="1"/>
        <line x1="35" y1="110" x2="50" y2="110" stroke="#654321" stroke-width="1"/>
        <!-- Звезда (вдохновение) -->
        <polygon points="120,40 125,50 135,50 127,57 130,67 120,62 110,67 113,57 105,50 115,50" fill="#FFD700"/>
      </svg>
    `;
  }

  private createTolstoyIllustration(): string {
    return `
      <svg viewBox="0 0 200 200" xmlns="http://www.w3.org/2000/svg">
        <defs>
          <linearGradient id="tolstoyGrad" x1="0%" y1="0%" x2="100%" y2="100%">
            <stop offset="0%" style="stop-color:#2F4F4F;stop-opacity:1" />
            <stop offset="100%" style="stop-color:#708090;stop-opacity:1" />
          </linearGradient>
        </defs>
        <!-- Борода -->
        <path d="M80 60 Q70 80 60 100 Q70 120 80 140 Q90 120 100 100 Q90 80 80 60" fill="url(#tolstoyGrad)"/>
        <!-- Очки -->
        <circle cx="75" cy="50" r="8" fill="none" stroke="#2F4F4F" stroke-width="2"/>
        <circle cx="95" cy="50" r="8" fill="none" stroke="#2F4F4F" stroke-width="2"/>
        <line x1="83" y1="50" x2="87" y2="50" stroke="#2F4F4F" stroke-width="2"/>
        <!-- Книга "Война и мир" -->
        <rect x="30" y="120" width="50" height="60" fill="#8B4513" stroke="#654321" stroke-width="2"/>
        <text x="55" y="140" text-anchor="middle" font-family="serif" font-size="8" fill="#654321">ВОЙНА</text>
        <text x="55" y="150" text-anchor="middle" font-family="serif" font-size="8" fill="#654321">И МИР</text>
        <!-- Перо -->
        <path d="M120 100 Q130 90 140 100 Q150 110 140 120 L130 130 Q120 120 120 100" fill="#8B4513"/>
      </svg>
    `;
  }

  private createDostoevskyIllustration(): string {
    return `
      <svg viewBox="0 0 200 200" xmlns="http://www.w3.org/2000/svg">
        <defs>
          <linearGradient id="dostoevskyGrad" x1="0%" y1="0%" x2="100%" y2="100%">
            <stop offset="0%" style="stop-color:#2F4F4F;stop-opacity:1" />
            <stop offset="100%" style="stop-color:#696969;stop-opacity:1" />
          </linearGradient>
        </defs>
        <!-- Голова -->
        <circle cx="100" cy="80" r="40" fill="url(#dostoevskyGrad)"/>
        <!-- Глаза (глубокие) -->
        <circle cx="85" cy="75" r="3" fill="#000"/>
        <circle cx="115" cy="75" r="3" fill="#000"/>
        <!-- Брови (нахмуренные) -->
        <path d="M75 65 Q85 60 95 65" stroke="#000" stroke-width="2" fill="none"/>
        <path d="M105 65 Q115 60 125 65" stroke="#000" stroke-width="2" fill="none"/>
        <!-- Книга "Преступление и наказание" -->
        <rect x="40" y="140" width="60" height="40" fill="#8B4513" stroke="#654321" stroke-width="2"/>
        <text x="70" y="155" text-anchor="middle" font-family="serif" font-size="6" fill="#654321">ПРЕСТУПЛЕНИЕ</text>
        <text x="70" y="165" text-anchor="middle" font-family="serif" font-size="6" fill="#654321">И НАКАЗАНИЕ</text>
        <!-- Крест -->
        <line x1="120" y1="120" x2="120" y2="140" stroke="#8B4513" stroke-width="3"/>
        <line x1="115" y1="130" x2="125" y2="130" stroke="#8B4513" stroke-width="3"/>
      </svg>
    `;
  }

  private createChekhovIllustration(): string {
    return `
      <svg viewBox="0 0 200 200" xmlns="http://www.w3.org/2000/svg">
        <defs>
          <linearGradient id="chekhovGrad" x1="0%" y1="0%" x2="100%" y2="100%">
            <stop offset="0%" style="stop-color:#F5DEB3;stop-opacity:1" />
            <stop offset="100%" style="stop-color:#DEB887;stop-opacity:1" />
          </linearGradient>
        </defs>
        <!-- Медицинский крест -->
        <line x1="100" y1="40" x2="100" y2="80" stroke="#DC143C" stroke-width="4"/>
        <line x1="90" y1="60" x2="110" y2="60" stroke="#DC143C" stroke-width="4"/>
        <!-- Очки -->
        <circle cx="85" cy="100" r="8" fill="none" stroke="#2F4F4F" stroke-width="2"/>
        <circle cx="115" cy="100" r="8" fill="none" stroke="#2F4F4F" stroke-width="2"/>
        <line x1="93" y1="100" x2="107" y2="100" stroke="#2F4F4F" stroke-width="2"/>
        <!-- Книга пьес -->
        <rect x="50" y="130" width="40" height="50" fill="#8B4513" stroke="#654321" stroke-width="2"/>
        <text x="70" y="145" text-anchor="middle" font-family="serif" font-size="6" fill="#654321">ЧАЙКА</text>
        <text x="70" y="155" text-anchor="middle" font-family="serif" font-size="6" fill="#654321">ВИШНЕВЫЙ</text>
        <text x="70" y="165" text-anchor="middle" font-family="serif" font-size="6" fill="#654321">САД</text>
        <!-- Перо -->
        <path d="M130 80 Q140 70 150 80 Q160 90 150 100 L140 110 Q130 100 130 80" fill="#8B4513"/>
      </svg>
    `;
  }

  private createGogolIllustration(): string {
    return `
      <svg viewBox="0 0 200 200" xmlns="http://www.w3.org/2000/svg">
        <defs>
          <linearGradient id="gogolGrad" x1="0%" y1="0%" x2="100%" y2="100%">
            <stop offset="0%" style="stop-color:#8B4513;stop-opacity:1" />
            <stop offset="100%" style="stop-color:#A0522D;stop-opacity:1" />
          </linearGradient>
        </defs>
        <!-- Цилиндр -->
        <rect x="80" y="30" width="40" height="20" fill="#000" stroke="#333" stroke-width="1"/>
        <ellipse cx="100" cy="30" rx="20" ry="5" fill="#000"/>
        <!-- Лицо -->
        <circle cx="100" cy="80" r="30" fill="url(#gogolGrad)"/>
        <!-- Усы -->
        <path d="M85 75 Q90 70 95 75 Q100 80 105 75 Q110 70 115 75" stroke="#000" stroke-width="2" fill="none"/>
        <!-- Книга "Мертвые души" -->
        <rect x="40" y="130" width="50" height="60" fill="#8B4513" stroke="#654321" stroke-width="2"/>
        <text x="65" y="150" text-anchor="middle" font-family="serif" font-size="7" fill="#654321">МЕРТВЫЕ</text>
        <text x="65" y="160" text-anchor="middle" font-family="serif" font-size="7" fill="#654321">ДУШИ</text>
        <!-- Призрак -->
        <path d="M130 100 Q140 90 150 100 Q160 110 150 120 Q140 130 130 120 Q120 110 130 100" fill="rgba(200,200,200,0.3)"/>
      </svg>
    `;
  }

  private createTurgenevIllustration(): string {
    return `
      <svg viewBox="0 0 200 200" xmlns="http://www.w3.org/2000/svg">
        <defs>
          <linearGradient id="turgenevGrad" x1="0%" y1="0%" x2="100%" y2="100%">
            <stop offset="0%" style="stop-color:#F5DEB3;stop-opacity:1" />
            <stop offset="100%" style="stop-color:#DEB887;stop-opacity:1" />
          </linearGradient>
        </defs>
        <!-- Шляпа -->
        <ellipse cx="100" cy="50" rx="25" ry="8" fill="#8B4513"/>
        <ellipse cx="100" cy="45" rx="20" ry="5" fill="#654321"/>
        <!-- Лицо -->
        <circle cx="100" cy="80" r="25" fill="url(#turgenevGrad)"/>
        <!-- Борода -->
        <path d="M90 90 Q85 100 80 110 Q85 120 90 130 Q95 120 100 110 Q105 120 110 130 Q115 120 120 110 Q115 100 110 90" fill="#8B4513"/>
        <!-- Книга "Отцы и дети" -->
        <rect x="50" y="140" width="45" height="50" fill="#8B4513" stroke="#654321" stroke-width="2"/>
        <text x="72" y="160" text-anchor="middle" font-family="serif" font-size="6" fill="#654321">ОТЦЫ</text>
        <text x="72" y="170" text-anchor="middle" font-family="serif" font-size="6" fill="#654321">И ДЕТИ</text>
        <!-- Перо -->
        <path d="M130 90 Q140 80 150 90 Q160 100 150 110 L140 120 Q130 110 130 90" fill="#8B4513"/>
      </svg>
    `;
  }

  private createLermontovIllustration(): string {
    return `
      <svg viewBox="0 0 200 200" xmlns="http://www.w3.org/2000/svg">
        <defs>
          <linearGradient id="lermontovGrad" x1="0%" y1="0%" x2="100%" y2="100%">
            <stop offset="0%" style="stop-color:#F5DEB3;stop-opacity:1" />
            <stop offset="100%" style="stop-color:#DEB887;stop-opacity:1" />
          </linearGradient>
        </defs>
        <!-- Военная фуражка -->
        <rect x="80" y="30" width="40" height="25" fill="#2F4F4F"/>
        <ellipse cx="100" cy="30" rx="20" ry="5" fill="#000"/>
        <!-- Лицо -->
        <circle cx="100" cy="80" r="25" fill="url(#lermontovGrad)"/>
        <!-- Усы -->
        <path d="M90 75 Q95 70 100 75 Q105 70 110 75" stroke="#000" stroke-width="2" fill="none"/>
        <!-- Книга "Герой нашего времени" -->
        <rect x="40" y="130" width="50" height="60" fill="#8B4513" stroke="#654321" stroke-width="2"/>
        <text x="65" y="150" text-anchor="middle" font-family="serif" font-size="5" fill="#654321">ГЕРОЙ</text>
        <text x="65" y="160" text-anchor="middle" font-family="serif" font-size="5" fill="#654321">НАШЕГО</text>
        <text x="65" y="170" text-anchor="middle" font-family="serif" font-size="5" fill="#654321">ВРЕМЕНИ</text>
        <!-- Шпага -->
        <line x1="130" y1="50" x2="130" y2="120" stroke="#C0C0C0" stroke-width="3"/>
        <rect x="125" y="45" width="10" height="15" fill="#8B4513"/>
      </svg>
    `;
  }

  private createGorkyIllustration(): string {
    return `
      <svg viewBox="0 0 200 200" xmlns="http://www.w3.org/2000/svg">
        <defs>
          <linearGradient id="gorkyGrad" x1="0%" y1="0%" x2="100%" y2="100%">
            <stop offset="0%" style="stop-color:#8B4513;stop-opacity:1" />
            <stop offset="100%" style="stop-color:#A0522D;stop-opacity:1" />
          </linearGradient>
        </defs>
        <!-- Рабочая кепка -->
        <ellipse cx="100" cy="45" rx="25" ry="8" fill="#2F4F4F"/>
        <!-- Лицо -->
        <circle cx="100" cy="80" r="30" fill="url(#gorkyGrad)"/>
        <!-- Борода -->
        <path d="M85 90 Q80 100 75 110 Q80 120 85 130 Q90 120 95 110 Q100 120 105 130 Q110 120 115 110 Q110 100 105 90" fill="#8B4513"/>
        <!-- Книга "Мать" -->
        <rect x="40" y="140" width="45" height="50" fill="#8B4513" stroke="#654321" stroke-width="2"/>
        <text x="62" y="160" text-anchor="middle" font-family="serif" font-size="8" fill="#654321">МАТЬ</text>
        <!-- Молот -->
        <rect x="130" y="80" width="20" height="8" fill="#C0C0C0"/>
        <rect x="135" y="70" width="10" height="20" fill="#8B4513"/>
      </svg>
    `;
  }

  private createMayakovskyIllustration(): string {
    return `
      <svg viewBox="0 0 200 200" xmlns="http://www.w3.org/2000/svg">
        <defs>
          <linearGradient id="mayakovskyGrad" x1="0%" y1="0%" x2="100%" y2="100%">
            <stop offset="0%" style="stop-color:#F5DEB3;stop-opacity:1" />
            <stop offset="100%" style="stop-color:#DEB887;stop-opacity:1" />
          </linearGradient>
        </defs>
        <!-- Лицо -->
        <circle cx="100" cy="80" r="30" fill="url(#mayakovskyGrad)"/>
        <!-- Усы -->
        <path d="M90 75 Q95 70 100 75 Q105 70 110 75" stroke="#000" stroke-width="2" fill="none"/>
        <!-- Книга стихов -->
        <rect x="40" y="130" width="50" height="60" fill="#8B4513" stroke="#654321" stroke-width="2"/>
        <text x="65" y="150" text-anchor="middle" font-family="serif" font-size="6" fill="#654321">СТИХИ</text>
        <text x="65" y="160" text-anchor="middle" font-family="serif" font-size="6" fill="#654321">О РЕВОЛЮЦИИ</text>
        <!-- Молот и серп -->
        <rect x="130" y="80" width="15" height="8" fill="#C0C0C0"/>
        <ellipse cx="140" cy="100" rx="8" ry="15" fill="#C0C0C0"/>
        <!-- Звезда -->
        <polygon points="120,40 125,50 135,50 127,57 130,67 120,62 110,67 113,57 105,50 115,50" fill="#FF0000"/>
      </svg>
    `;
  }

  private createEseninIllustration(): string {
    return `
      <svg viewBox="0 0 200 200" xmlns="http://www.w3.org/2000/svg">
        <defs>
          <linearGradient id="eseninGrad" x1="0%" y1="0%" x2="100%" y2="100%">
            <stop offset="0%" style="stop-color:#F5DEB3;stop-opacity:1" />
            <stop offset="100%" style="stop-color:#DEB887;stop-opacity:1" />
          </linearGradient>
        </defs>
        <!-- Лицо -->
        <circle cx="100" cy="80" r="25" fill="url(#eseninGrad)"/>
        <!-- Кудри -->
        <path d="M80 60 Q75 50 80 40 Q85 30 90 40 Q95 50 90 60" fill="#8B4513"/>
        <path d="M110 60 Q105 50 110 40 Q115 30 120 40 Q125 50 120 60" fill="#8B4513"/>
        <!-- Книга стихов -->
        <rect x="40" y="130" width="45" height="50" fill="#8B4513" stroke="#654321" stroke-width="2"/>
        <text x="62" y="150" text-anchor="middle" font-family="serif" font-size="6" fill="#654321">СТИХИ</text>
        <text x="62" y="160" text-anchor="middle" font-family="serif" font-size="6" fill="#654321">О РУСИ</text>
        <!-- Береза -->
        <line x1="130" y1="60" x2="130" y2="120" stroke="#8B4513" stroke-width="3"/>
        <ellipse cx="130" cy="50" rx="15" ry="25" fill="#90EE90" opacity="0.7"/>
      </svg>
    `;
  }

  private createDefaultIllustration(): string {
    return `
      <svg viewBox="0 0 200 200" xmlns="http://www.w3.org/2000/svg">
        <defs>
          <linearGradient id="defaultGrad" x1="0%" y1="0%" x2="100%" y2="100%">
            <stop offset="0%" style="stop-color:#8B4513;stop-opacity:1" />
            <stop offset="100%" style="stop-color:#A0522D;stop-opacity:1" />
          </linearGradient>
        </defs>
        <!-- Книга -->
        <rect x="60" y="80" width="80" height="100" fill="url(#defaultGrad)" stroke="#654321" stroke-width="3"/>
        <line x1="70" y1="100" x2="130" y2="100" stroke="#654321" stroke-width="2"/>
        <line x1="70" y1="120" x2="130" y2="120" stroke="#654321" stroke-width="2"/>
        <line x1="70" y1="140" x2="130" y2="140" stroke="#654321" stroke-width="2"/>
        <!-- Перо -->
        <path d="M40 60 Q50 50 60 60 Q70 70 60 80 L50 90 Q40 80 40 60" fill="#8B4513"/>
        <!-- Звезда -->
        <polygon points="140,60 145,70 155,70 147,77 150,87 140,82 130,87 133,77 125,70 135,70" fill="#FFD700"/>
      </svg>
    `;
  }

  // Создание CSS стилей для иллюстраций
  createIllustrationStyles(): void {
    if (document.getElementById('illustration-styles')) return;

    const style = document.createElement('style');
    style.id = 'illustration-styles';
    style.textContent = `
      .author-illustration {
        width: 60px;
        height: 60px;
        border-radius: 50%;
        background: linear-gradient(135deg, 
          var(--app-future-dusk) 0%, 
          var(--app-primary) 50%, 
          var(--app-historical-gold) 100%);
        display: flex;
        align-items: center;
        justify-content: center;
        box-shadow: 
          0 4px 15px rgba(0, 0, 0, 0.2),
          0 2px 8px rgba(0, 0, 0, 0.1),
          inset 0 1px 0 rgba(255, 255, 255, 0.3);
        position: relative;
        overflow: hidden;
        transition: transform 0.3s ease;
      }

      .author-illustration:hover {
        transform: scale(1.1) rotateY(10deg);
      }

      .author-illustration svg {
        width: 40px;
        height: 40px;
        filter: drop-shadow(0 2px 4px rgba(0, 0, 0, 0.3));
      }

      .author-illustration::before {
        content: '';
        position: absolute;
        top: 0;
        left: 0;
        right: 0;
        bottom: 0;
        background: radial-gradient(circle at 30% 20%, 
          rgba(255, 255, 255, 0.3) 0%, 
          transparent 50%);
        pointer-events: none;
      }
    `;
    document.head.appendChild(style);
  }
}
