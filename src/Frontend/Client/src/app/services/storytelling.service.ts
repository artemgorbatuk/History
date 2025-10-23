import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class StorytellingService {
  private currentStory: any = null;
  private storyProgress = 0;
  private isStoryPlaying = false;
  private storyElements: HTMLElement[] = [];
  private isNavigating = false; // Флаг для блокировки обновления timeline во время навигации

  constructor() { }

  // Инициализация сторителлинга
  initializeStorytelling(): void {
    this.setupStoryElements();
    this.setupScrollTriggers();
    this.setupKeyboardNavigation();
    this.setupTouchGestures();
  }

  private setupStoryElements(): void {
    // Находим все элементы истории для 5 точек timeline
    const hero = document.querySelector('.history-hero') as HTMLElement;
    const scrollSections = Array.from(document.querySelectorAll('.scroll-section')) as HTMLElement[];
    const modularSection = document.querySelector('.modular-section') as HTMLElement;
    
    this.storyElements = [hero, ...scrollSections, modularSection].filter(Boolean);
    
    // Отладочная информация (отключено)
    // console.log('Found story elements:', this.storyElements.length);
    // this.storyElements.forEach((element, index) => {
    //   console.log(`Element ${index}:`, element.className);
    // });
    
    // Добавляем классы для анимации
    this.storyElements.forEach((element, index) => {
      element.classList.add('story-element');
      element.setAttribute('data-story-index', index.toString());
      element.style.opacity = '0';
      element.style.transform = 'translateY(50px)';
    });
  }

  private setupScrollTriggers(): void {
    const observer = new IntersectionObserver((entries) => {
      entries.forEach(entry => {
        if (entry.isIntersecting) {
          this.animateStoryElement(entry.target as HTMLElement);
        }
      });
    }, {
      threshold: 0.3,
      rootMargin: '0px 0px -100px 0px'
    });

    this.storyElements.forEach(element => {
      observer.observe(element);
    });
  }

  private setupKeyboardNavigation(): void {
    document.addEventListener('keydown', (event) => {
      switch(event.key) {
        case 'ArrowDown':
        case ' ':
          event.preventDefault();
          this.nextStoryElement();
          break;
        case 'ArrowUp':
          event.preventDefault();
          this.previousStoryElement();
          break;
        case 'Home':
          event.preventDefault();
          this.goToStoryStart();
          break;
        case 'End':
          event.preventDefault();
          this.goToStoryEnd();
          break;
      }
    });
  }

  private setupTouchGestures(): void {
    let startY = 0;
    let startX = 0;

    document.addEventListener('touchstart', (event) => {
      startY = event.touches[0].clientY;
      startX = event.touches[0].clientX;
    });

    document.addEventListener('touchend', (event) => {
      const endY = event.changedTouches[0].clientY;
      const endX = event.changedTouches[0].clientX;
      const deltaY = startY - endY;
      const deltaX = startX - endX;

      if (Math.abs(deltaY) > Math.abs(deltaX) && Math.abs(deltaY) > 50) {
        if (deltaY > 0) {
          this.nextStoryElement();
        } else {
          this.previousStoryElement();
        }
      }
    });
  }

  // Анимация элементов истории
  private animateStoryElement(element: HTMLElement): void {
    const index = parseInt(element.getAttribute('data-story-index') || '0');
    const delay = index * 200;

    setTimeout(() => {
      element.style.transition = 'all 0.8s cubic-bezier(0.4, 0, 0.2, 1)';
      element.style.opacity = '1';
      element.style.transform = 'translateY(0)';
      
      // Добавляем эффект появления
      this.addRevealEffect(element);
    }, delay);
  }

  private addRevealEffect(element: HTMLElement): void {
    // Эффект мерцания
    element.style.boxShadow = '0 0 20px rgba(83, 52, 131, 0.3)';
    setTimeout(() => {
      element.style.boxShadow = '';
    }, 1000);

    // Эффект частиц
    this.createParticleEffect(element);
  }

  private createParticleEffect(element: HTMLElement): void {
    const rect = element.getBoundingClientRect();
    const centerX = rect.left + rect.width / 2;
    const centerY = rect.top + rect.height / 2;

    for (let i = 0; i < 5; i++) {
      const particle = document.createElement('div');
      particle.className = 'story-particle';
      particle.style.position = 'fixed';
      particle.style.left = centerX + 'px';
      particle.style.top = centerY + 'px';
      particle.style.width = '4px';
      particle.style.height = '4px';
      particle.style.background = 'var(--app-future-dusk)';
      particle.style.borderRadius = '50%';
      particle.style.pointerEvents = 'none';
      particle.style.zIndex = '1000';

      document.body.appendChild(particle);

      const angle = (Math.PI * 2 * i) / 5;
      const distance = 50 + Math.random() * 30;
      const endX = centerX + Math.cos(angle) * distance;
      const endY = centerY + Math.sin(angle) * distance;

      particle.animate([
        { transform: 'translate(0, 0) scale(1)', opacity: 1 },
        { transform: `translate(${endX - centerX}px, ${endY - centerY}px) scale(0)`, opacity: 0 }
      ], {
        duration: 1000,
        easing: 'cubic-bezier(0.4, 0, 0.2, 1)'
      }).onfinish = () => {
        particle.remove();
      };
    }
  }

  // Навигация по истории
  nextStoryElement(): void {
    const currentIndex = this.getCurrentStoryIndex();
    
    // Устанавливаем флаг навигации
    this.isNavigating = true;
    
    if (currentIndex < this.storyElements.length - 1) {
      this.storyElements[currentIndex + 1].scrollIntoView({ 
        behavior: 'smooth',
        block: 'center'
      });
      
      // Принудительно обновляем timeline после навигации
      setTimeout(() => {
        this.updateTimelineAfterNavigation(currentIndex + 1);
        this.isNavigating = false; // Сбрасываем флаг
      }, 500);
    } else {
      // Если мы на последнем элементе, убедимся, что мы действительно внизу
      if (window.scrollY + window.innerHeight < document.documentElement.scrollHeight - 100) {
        window.scrollTo({
          top: document.documentElement.scrollHeight,
          behavior: 'smooth'
        });
      }
      
      // Принудительно обновляем timeline для последнего элемента
      setTimeout(() => {
        this.updateTimelineAfterNavigation(this.storyElements.length - 1);
        this.isNavigating = false; // Сбрасываем флаг
      }, 500);
    }
  }

  previousStoryElement(): void {
    const currentIndex = this.getCurrentStoryIndex();
    if (currentIndex > 0) {
      this.storyElements[currentIndex - 1].scrollIntoView({ 
        behavior: 'smooth',
        block: 'center'
      });
    }
  }

  goToStoryStart(): void {
    if (this.storyElements.length > 0) {
      this.storyElements[0].scrollIntoView({ 
        behavior: 'smooth',
        block: 'center'
      });
    }
  }

  goToStoryEnd(): void {
    if (this.storyElements.length > 0) {
      this.storyElements[this.storyElements.length - 1].scrollIntoView({ 
        behavior: 'smooth',
        block: 'center'
      });
    }
  }

  private getCurrentStoryIndex(): number {
    const scrollPosition = window.scrollY + window.innerHeight / 2;
    let closestIndex = 0;
    let closestDistance = Infinity;

    this.storyElements.forEach((element, index) => {
      const rect = element.getBoundingClientRect();
      const elementCenter = rect.top + rect.height / 2 + window.scrollY;
      const distance = Math.abs(scrollPosition - elementCenter);

      if (distance < closestDistance) {
        closestDistance = distance;
        closestIndex = index;
      }
    });

    // Специальная логика для последнего элемента
    if (closestIndex === this.storyElements.length - 1) {
      const lastElement = this.storyElements[closestIndex];
      const rect = lastElement.getBoundingClientRect();
      
      // Если мы находимся в нижней части страницы, принудительно возвращаем последний индекс
      if (window.scrollY + window.innerHeight >= document.documentElement.scrollHeight - 100) {
        return this.storyElements.length - 1;
      }
    }

    return closestIndex;
  }

  // Принудительное обновление timeline после навигации
  private updateTimelineAfterNavigation(targetIndex: number): void {
    const timeline = document.querySelector('.story-timeline-container');
    if (!timeline) return;

    const dots = timeline.querySelectorAll('.timeline-dot');
    const progress = timeline.querySelector('.timeline-progress') as HTMLElement;

    // Обновляем активные точки
    dots.forEach((dot, index) => {
      dot.classList.toggle('active', index === targetIndex);
    });

    // Обновляем прогресс
    if (progress) {
      // Точная формула: padding_top + (индекс * gap) + радиус_точки
      // 10px + (индекс * 54.5px) + 11px
      let progressHeight = 10 + (targetIndex * 54.5) + 11;
      
      // Если это последняя точка (индекс 4), добавляем "выход" как у первой точки
      if (targetIndex === 4) {
        progressHeight += 18; // Добавляем смещение, чтобы линия вышла за центр последней точки
      }
      
      progress.style.height = `${progressHeight}px`;
    }
  }

  // Создание интерактивной временной шкалы
  createTimeline(): void {
    // Определяем основные секции для навигации
    const mainSections = [
      { name: 'Главная', selector: '.history-hero' },
      { name: 'Истории', selector: '.scroll-section:nth-child(1)' },
      { name: 'Эпохи', selector: '.scroll-section:nth-child(2)' },
      { name: 'Вдохновение', selector: '.scroll-section:nth-child(3)' },
      { name: 'Великие люди', selector: '.modular-section-title' }
    ];

    const timeline = document.createElement('div');
    timeline.className = 'story-timeline-container';
    timeline.innerHTML = `
      <div class="timeline-line"></div>
      <div class="timeline-progress"></div>
      <div class="timeline-dots">
        ${mainSections.map((section, index) => 
          `<div class="timeline-dot" data-index="${index}" title="${section.name}"></div>`
        ).join('')}
      </div>
    `;

    document.body.appendChild(timeline);
    this.setupTimelineStyles();
    this.setupTimelineInteractions(timeline, mainSections);
  }

  private setupTimelineStyles(): void {
    if (document.getElementById('timeline-styles')) return;

    const style = document.createElement('style');
    style.id = 'timeline-styles';
    style.textContent = `
      .story-timeline-container {
        position: fixed;
        right: 20px;
        top: 50%;
        transform: translateY(-50%);
        z-index: 1000;
        display: flex;
        flex-direction: column;
        align-items: center;
        gap: 10px;
      }

      .timeline-line {
        width: 2px;
        height: 260px;
        background: var(--app-border-light);
        position: relative;
      }

      .timeline-progress {
        position: absolute;
        top: 0;
        left: 0;
        width: 100%;
        height: 0%;
        background: var(--app-future-dusk);
        transition: height 0.3s ease;
      }

      .timeline-dots {
        position: absolute;
        top: 0;
        left: 50%;
        transform: translateX(-50%);
        display: flex;
        flex-direction: column;
        gap: 40px;
        padding: 10px 0;
      }

      .timeline-dot {
        width: 16px;
        height: 16px;
        border-radius: 50%;
        background: var(--app-border-light);
        cursor: pointer;
        transition: all 0.3s ease;
        border: 3px solid var(--app-bg-primary);
        position: relative;
      }

      .timeline-dot::before {
        content: attr(title);
        position: absolute;
        right: 25px;
        top: 50%;
        transform: translateY(-50%);
        background: var(--app-glass-bg);
        backdrop-filter: var(--app-blur-md);
        color: var(--app-text-primary);
        padding: 4px 8px;
        border-radius: 4px;
        font-size: 12px;
        white-space: nowrap;
        opacity: 0;
        pointer-events: none;
        transition: opacity 0.3s ease;
      }

      .timeline-dot:hover::before {
        opacity: 1;
      }

      .timeline-dot:hover {
        background: var(--app-future-dusk);
        transform: scale(1.2);
      }

      .timeline-dot.active {
        background: var(--app-future-dusk);
        box-shadow: 0 0 10px rgba(83, 52, 131, 0.5);
      }
    `;
    document.head.appendChild(style);
  }

  private setupTimelineInteractions(timeline: HTMLElement, mainSections: any[]): void {
    const dots = timeline.querySelectorAll('.timeline-dot');
    const progress = timeline.querySelector('.timeline-progress') as HTMLElement;

    dots.forEach((dot, index) => {
      dot.addEventListener('click', () => {
        const section = document.querySelector(mainSections[index].selector) as HTMLElement;
        if (section) {
          section.scrollIntoView({ 
            behavior: 'smooth',
            block: 'center'
          });
          
          // Обновляем прогресс сразу при клике
          if (progress) {
            // Точная формула: padding_top + (индекс * gap) + радиус_точки
            // Центр 3-й точки (индекс 2) должен быть 130px (середина 260px)
            // 130px - 10px (padding) - 11px (радиус) = 109px
            // 109px ÷ 2 промежутка = 54.5px на промежуток
            // Позиция точки: 10px + (индекс * 54.5px) + 11px
            let progressHeight = 10 + (index * 54.5) + 11;
            
            // Если это последняя точка (индекс 4), добавляем "выход" как у первой точки
            if (index === 4) {
              progressHeight += 18; // Добавляем смещение, чтобы линия вышла за центр последней точки
            }
            progress.style.height = `${progressHeight}px`;
          }
        }
      });
    });

    // Обновление прогресса при скролле
    window.addEventListener('scroll', () => {
      // Блокируем обновление во время навигации по клавишам
      if (this.isNavigating) {
        return;
      }
      
      // Обновление активной точки на основе видимых секций
      const activeIndex = this.updateActiveTimelineDot(dots, mainSections);
      
      // Обновление прогресса на основе активной точки
      if (progress) {
        // Точная формула: padding_top + (индекс * gap) + радиус_точки
        // Центр 3-й точки (индекс 2) должен быть 130px (середина 260px)
        // 130px - 10px (padding) - 11px (радиус) = 109px
        // 109px ÷ 2 промежутка = 54.5px на промежуток
        // Позиция точки: 10px + (индекс * 54.5px) + 11px
        let progressHeight = 10 + (activeIndex * 54.5) + 11;
        
        // Если это последняя точка (индекс 4), добавляем "выход" как у первой точки
        if (activeIndex === 4) {
          progressHeight += 18; // Добавляем смещение, чтобы линия вышла за центр последней точки
        }
        progress.style.height = `${progressHeight}px`;
      }
    });
  }

  private updateActiveTimelineDot(dots: NodeListOf<Element>, mainSections: any[]): number {
    let activeIndex = 0;
    
    mainSections.forEach((section, index) => {
      const element = document.querySelector(section.selector) as HTMLElement;
      if (element) {
        const rect = element.getBoundingClientRect();
        const isVisible = rect.top < window.innerHeight / 2 && rect.bottom > window.innerHeight / 2;
        if (isVisible) {
          activeIndex = index;
        }
      }
    });

    dots.forEach((dot, index) => {
      dot.classList.toggle('active', index === activeIndex);
    });

    return activeIndex;
  }

  // Создание интерактивных подсказок
  createStoryHints(): void {
    const hints = [
      { text: 'Используйте стрелки ↑↓ для навигации', key: 'ArrowUp' },
      { text: 'Пробел для следующей истории', key: ' ' },
      { text: 'Home/End для начала/конца', key: 'Home' },
      { text: 'Свайп вверх/вниз на мобильных', key: 'Touch' }
    ];

    hints.forEach((hint, index) => {
      setTimeout(() => {
        this.showHint(hint.text);
      }, index * 3000);
    });
  }

  private showHint(text: string): void {
    const hint = document.createElement('div');
    hint.className = 'story-hint';
    hint.textContent = text;
    hint.style.cssText = `
      position: fixed;
      bottom: 20px;
      left: 50%;
      transform: translateX(-50%);
      background: var(--app-glass-bg);
      backdrop-filter: var(--app-blur-md);
      color: var(--app-text-primary);
      padding: 12px 24px;
      border-radius: 25px;
      box-shadow: var(--app-shadow-lg);
      z-index: 1000;
      font-size: 14px;
      opacity: 0;
      transition: opacity 0.3s ease;
    `;

    document.body.appendChild(hint);

    // Анимация появления
    setTimeout(() => {
      hint.style.opacity = '1';
    }, 100);

    // Автоматическое скрытие
    setTimeout(() => {
      hint.style.opacity = '0';
      setTimeout(() => {
        hint.remove();
      }, 300);
    }, 3000);
  }

  // Получение прогресса истории
  getStoryProgress(): number {
    return this.storyProgress;
  }

  // Получение статуса воспроизведения
  isStoryPlayingStatus(): boolean {
    return this.isStoryPlaying;
  }
}
