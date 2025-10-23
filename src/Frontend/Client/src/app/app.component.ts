import { Component, OnInit } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { CommonModule } from '@angular/common';
import { AiEffectsService } from './services/ai-effects.service';
import { ScrollInteractionService } from './services/scroll-interaction.service';
import { StorytellingService } from './services/storytelling.service';

@Component({
    selector: 'app-root',
    imports: [RouterOutlet, CommonModule],
    templateUrl: './app.component.html',
    styleUrls: ['./app.component.css']
})
export class AppComponent implements OnInit {
  title = 'History Client';
  isDarkTheme = false;

  constructor(
    private aiEffectsService: AiEffectsService,
    private scrollInteractionService: ScrollInteractionService,
    private storytellingService: StorytellingService
  ) { }

  ngOnInit() {
    // Проверяем сохраненную тему или системные настройки
    const savedTheme = localStorage.getItem('theme');
    const prefersDark = window.matchMedia('(prefers-color-scheme: dark)').matches;
    
    this.isDarkTheme = savedTheme ? savedTheme === 'dark' : prefersDark;
    this.applyTheme();
    
    // Инициализируем скроллителлинг
    this.initScrollStorytelling();
    
    // Инициализируем ИИ-эффекты
    this.initAIEffects();
    
    // Инициализируем динамичную прокрутку
    this.initDynamicScroll();
    
    // Инициализируем сторителлинг
    this.initStorytelling();
  }

  toggleTheme() {
    this.isDarkTheme = !this.isDarkTheme;
    this.applyTheme();
    localStorage.setItem('theme', this.isDarkTheme ? 'dark' : 'light');
  }

  private applyTheme() {
    const body = document.body;
    if (this.isDarkTheme) {
      body.setAttribute('data-theme', 'dark');
    } else {
      body.removeAttribute('data-theme');
    }
  }

  private initScrollStorytelling() {
    // Ждем загрузки DOM
    setTimeout(() => {
      const sections = document.querySelectorAll('.scroll-section');
      
      const observer = new IntersectionObserver((entries) => {
        entries.forEach(entry => {
          if (entry.isIntersecting) {
            const title = entry.target.querySelector('.scroll-title');
            const text = entry.target.querySelector('.scroll-text');
            const visual = entry.target.querySelector('.scroll-visual');
            
            if (title) title.classList.add('visible');
            if (text) text.classList.add('visible');
            if (visual) visual.classList.add('visible');
          }
        });
      }, {
        threshold: 0.3,
        rootMargin: '0px 0px -100px 0px'
      });

          sections.forEach(section => {
            observer.observe(section);
          });
        }, 100);
      }

      private initAIEffects() {
        // Ждем загрузки DOM
        setTimeout(() => {
          const heroElement = document.querySelector('.history-hero');
          if (heroElement) {
            this.aiEffectsService.generateParticleField(heroElement as HTMLElement);
            this.aiEffectsService.createMorphingShapes(heroElement as HTMLElement);
          }

          // const titleElement = document.querySelector('.history-title');
          // if (titleElement) {
          //   this.aiEffectsService.animateTextWithAI(titleElement as HTMLElement);
          // }

          const scrollSections = document.querySelectorAll('.scroll-section');
          scrollSections.forEach((section, index) => {
            this.aiEffectsService.generateAdaptiveGradient(
              section as HTMLElement, 
              `hsl(${200 + index * 30}, 60%, 20%)`
            );
          });
        }, 500);
      }

      private initDynamicScroll() {
        // Ждем загрузки DOM
        setTimeout(() => {
          const mainContent = document.querySelector('.app-main-content') as HTMLElement;
          if (mainContent) {
            // Включаем snap прокрутку для секций
            const scrollSections = document.querySelectorAll('.scroll-section');
            if (scrollSections.length > 0) {
              this.scrollInteractionService.enableSnapScroll(mainContent, Array.from(scrollSections) as HTMLElement[]);
            }

            // Включаем параллакс для hero секции
            const heroElement = document.querySelector('.history-hero') as HTMLElement;
            if (heroElement) {
              this.scrollInteractionService.enableParallaxScroll(mainContent, [heroElement]);
            }

            // Включаем волновую прокрутку для карточек
            const storyCards = document.querySelectorAll('.story-card');
            if (storyCards.length > 0) {
              storyCards.forEach(card => card.classList.add('wave-item'));
              this.scrollInteractionService.enableWaveScroll(mainContent);
            }

            // Включаем магнитную прокрутку для интерактивных элементов
            const interactiveElements = document.querySelectorAll('.portrait-frame, .action-btn');
            if (interactiveElements.length > 0) {
              interactiveElements.forEach(el => el.classList.add('magnetic-item'));
              this.scrollInteractionService.enableMagneticScroll(mainContent);
            }
          }
        }, 1000);
      }

      private initStorytelling() {
        // Ждем загрузки DOM
        setTimeout(() => {
          this.storytellingService.initializeStorytelling();
          this.storytellingService.createTimeline();
          this.storytellingService.createStoryHints();
        }, 2000);
      }
    }
