import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class ScrollInteractionService {
  private isHorizontalScroll = false;
  private isSnapScroll = false;
  private isParallaxScroll = false;
  private scrollDirection = 'vertical';
  private snapPoints: number[] = [];
  private currentSnapIndex = 0;

  constructor() { }

  // Горизонтальная прокрутка
  enableHorizontalScroll(container: HTMLElement): void {
    this.isHorizontalScroll = true;
    this.scrollDirection = 'horizontal';
    
    container.style.overflowX = 'auto';
    container.style.overflowY = 'hidden';
    container.style.display = 'flex';
    container.style.flexDirection = 'row';
    container.style.scrollBehavior = 'smooth';
    
    // Добавляем стили для горизонтальной прокрутки
    this.addHorizontalScrollStyles();
  }

  // Snap прокрутка
  enableSnapScroll(container: HTMLElement, snapElements: HTMLElement[]): void {
    this.isSnapScroll = true;
    this.snapPoints = snapElements.map(el => el.offsetTop);
    
    container.style.scrollSnapType = 'y mandatory';
    snapElements.forEach(el => {
      el.style.scrollSnapAlign = 'start';
      el.style.scrollSnapStop = 'always';
    });

    container.addEventListener('scroll', () => this.handleSnapScroll(container));
  }

  // Параллакс прокрутка
  enableParallaxScroll(container: HTMLElement, parallaxElements: HTMLElement[]): void {
    this.isParallaxScroll = true;
    
    container.addEventListener('scroll', () => {
      const scrollTop = container.scrollTop;
      const scrollHeight = container.scrollHeight - container.clientHeight;
      const scrollProgress = scrollTop / scrollHeight;

      parallaxElements.forEach((el, index) => {
        const speed = 0.5 + (index * 0.2);
        const yPos = -(scrollTop * speed);
        el.style.transform = `translateY(${yPos}px)`;
      });
    });
  }

  // Круговой скролл
  enableCircularScroll(container: HTMLElement): void {
    const items = container.querySelectorAll('.circular-item');
    const radius = 200;
    const centerX = container.offsetWidth / 2;
    const centerY = container.offsetHeight / 2;

    container.addEventListener('scroll', () => {
      const scrollTop = container.scrollTop;
      const maxScroll = container.scrollHeight - container.clientHeight;
      const angle = (scrollTop / maxScroll) * Math.PI * 2;

      items.forEach((item, index) => {
        const itemAngle = angle + (index * (Math.PI * 2 / items.length));
        const x = centerX + Math.cos(itemAngle) * radius;
        const y = centerY + Math.sin(itemAngle) * radius;
        
        (item as HTMLElement).style.transform = `translate(${x}px, ${y}px) rotate(${itemAngle}rad)`;
      });
    });
  }

  // Зигзагообразная прокрутка
  enableZigzagScroll(container: HTMLElement): void {
    const items = container.querySelectorAll('.zigzag-item');
    
    container.addEventListener('scroll', () => {
      const scrollTop = container.scrollTop;
      
      items.forEach((item, index) => {
        const rect = (item as HTMLElement).getBoundingClientRect();
        const isVisible = rect.top < window.innerHeight && rect.bottom > 0;
        
        if (isVisible) {
          const offset = (index % 2 === 0 ? 1 : -1) * 50;
          const progress = Math.min(1, Math.max(0, (window.innerHeight - rect.top) / window.innerHeight));
          const translateX = offset * (1 - progress);
          
          (item as HTMLElement).style.transform = `translateX(${translateX}px)`;
          (item as HTMLElement).style.opacity = progress.toString();
        }
      });
    });
  }

  // Магнитная прокрутка
  enableMagneticScroll(container: HTMLElement): void {
    const magneticElements = container.querySelectorAll('.magnetic-item');
    
    magneticElements.forEach(element => {
      element.addEventListener('mouseenter', () => {
        this.activateMagneticEffect(element as HTMLElement);
      });
      
      element.addEventListener('mouseleave', () => {
        this.deactivateMagneticEffect(element as HTMLElement);
      });
    });
  }

  private activateMagneticEffect(element: HTMLElement): void {
    element.style.transition = 'transform 0.3s ease-out';
    element.style.transform = 'scale(1.1) translateZ(20px)';
    element.style.zIndex = '10';
  }

  private deactivateMagneticEffect(element: HTMLElement): void {
    element.style.transform = 'scale(1) translateZ(0)';
    element.style.zIndex = '1';
  }

  // Волновая прокрутка
  enableWaveScroll(container: HTMLElement): void {
    const waveElements = container.querySelectorAll('.wave-item');
    
    container.addEventListener('scroll', () => {
      const scrollTop = container.scrollTop;
      
      waveElements.forEach((element, index) => {
        const rect = (element as HTMLElement).getBoundingClientRect();
        const isVisible = rect.top < window.innerHeight && rect.bottom > 0;
        
        if (isVisible) {
          const waveOffset = Math.sin((scrollTop + index * 100) * 0.01) * 20;
          (element as HTMLElement).style.transform = `translateY(${waveOffset}px)`;
        }
      });
    });
  }

  // 3D прокрутка
  enable3DScroll(container: HTMLElement): void {
    container.style.perspective = '1000px';
    container.style.transformStyle = 'preserve-3d';
    
    const items = container.querySelectorAll('.3d-item');
    
    container.addEventListener('scroll', () => {
      const scrollTop = container.scrollTop;
      const maxScroll = container.scrollHeight - container.clientHeight;
      const rotation = (scrollTop / maxScroll) * 360;
      
      container.style.transform = `rotateX(${rotation * 0.1}deg) rotateY(${rotation * 0.05}deg)`;
      
      items.forEach((item, index) => {
        const itemRotation = rotation + (index * 45);
        (item as HTMLElement).style.transform = `rotateY(${itemRotation}deg) translateZ(${index * 50}px)`;
      });
    });
  }

  // Обработка snap прокрутки
  private handleSnapScroll(container: HTMLElement): void {
    const scrollTop = container.scrollTop;
    const containerHeight = container.clientHeight;
    
    let closestIndex = 0;
    let closestDistance = Math.abs(scrollTop - this.snapPoints[0]);
    
    this.snapPoints.forEach((point, index) => {
      const distance = Math.abs(scrollTop - point);
      if (distance < closestDistance) {
        closestDistance = distance;
        closestIndex = index;
      }
    });
    
    if (closestIndex !== this.currentSnapIndex) {
      this.currentSnapIndex = closestIndex;
      this.onSnapChange(closestIndex);
    }
  }

  private onSnapChange(index: number): void {
    // Событие смены snap точки
    const event = new CustomEvent('snapChange', { detail: { index } });
    window.dispatchEvent(event);
  }

  // Прокрутка к следующей snap точке
  scrollToNextSnap(container: HTMLElement): void {
    if (!this.isSnapScroll || this.currentSnapIndex >= this.snapPoints.length - 1) return;
    
    this.currentSnapIndex++;
    container.scrollTo({
      top: this.snapPoints[this.currentSnapIndex],
      behavior: 'smooth'
    });
  }

  // Прокрутка к предыдущей snap точке
  scrollToPreviousSnap(container: HTMLElement): void {
    if (!this.isSnapScroll || this.currentSnapIndex <= 0) return;
    
    this.currentSnapIndex--;
    container.scrollTo({
      top: this.snapPoints[this.currentSnapIndex],
      behavior: 'smooth'
    });
  }

  // Добавление стилей для горизонтальной прокрутки
  private addHorizontalScrollStyles(): void {
    if (document.getElementById('horizontal-scroll-styles')) return;

    const style = document.createElement('style');
    style.id = 'horizontal-scroll-styles';
    style.textContent = `
      .horizontal-scroll {
        scrollbar-width: thin;
        scrollbar-color: var(--app-future-dusk) transparent;
      }
      
      .horizontal-scroll::-webkit-scrollbar {
        height: 8px;
      }
      
      .horizontal-scroll::-webkit-scrollbar-track {
        background: transparent;
      }
      
      .horizontal-scroll::-webkit-scrollbar-thumb {
        background: var(--app-future-dusk);
        border-radius: 4px;
      }
      
      .horizontal-scroll::-webkit-scrollbar-thumb:hover {
        background: var(--app-primary);
      }
    `;
    document.head.appendChild(style);
  }

  // Получение текущего направления прокрутки
  getScrollDirection(): string {
    return this.scrollDirection;
  }

  // Получение статуса snap прокрутки
  isSnapScrollEnabled(): boolean {
    return this.isSnapScroll;
  }

  // Получение текущего snap индекса
  getCurrentSnapIndex(): number {
    return this.currentSnapIndex;
  }
}
