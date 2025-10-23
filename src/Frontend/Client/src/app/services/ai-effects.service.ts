import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class AiEffectsService {
  private canvas: HTMLCanvasElement | null = null;
  private ctx: CanvasRenderingContext2D | null = null;
  private animationId: number | null = null;

  constructor() { }

  // ИИ-генерация частиц
  generateParticleField(element: HTMLElement): void {
    if (!element) return;

    this.canvas = document.createElement('canvas');
    this.ctx = this.canvas.getContext('2d');
    if (!this.ctx) return;

    this.canvas.style.position = 'absolute';
    this.canvas.style.top = '0';
    this.canvas.style.left = '0';
    this.canvas.style.width = '100%';
    this.canvas.style.height = '100%';
    this.canvas.style.pointerEvents = 'none';
    this.canvas.style.zIndex = '1';

    element.style.position = 'relative';
    element.appendChild(this.canvas);

    this.resizeCanvas();
    this.startParticleAnimation();

    window.addEventListener('resize', () => this.resizeCanvas());
  }

  private resizeCanvas(): void {
    if (!this.canvas) return;
    const rect = this.canvas.parentElement?.getBoundingClientRect();
    if (rect) {
      this.canvas.width = rect.width;
      this.canvas.height = rect.height;
    }
  }

  private startParticleAnimation(): void {
    const particles: Particle[] = [];
    const particleCount = 50;

    // Создаем частицы
    for (let i = 0; i < particleCount; i++) {
      particles.push(new Particle(
        Math.random() * (this.canvas?.width || 800),
        Math.random() * (this.canvas?.height || 600),
        Math.random() * 2 + 1,
        Math.random() * 2 - 1,
        Math.random() * 2 - 1,
        `hsl(${Math.random() * 60 + 200}, 70%, 60%)`
      ));
    }

    const animate = () => {
      if (!this.ctx || !this.canvas) return;

      this.ctx.clearRect(0, 0, this.canvas.width, this.canvas.height);

      particles.forEach(particle => {
        particle.update();
        particle.draw(this.ctx!);

        // Создаем соединения между близкими частицами
        particles.forEach(otherParticle => {
          const dx = particle.x - otherParticle.x;
          const dy = particle.y - otherParticle.y;
          const distance = Math.sqrt(dx * dx + dy * dy);

          if (distance < 100) {
            this.ctx!.beginPath();
            this.ctx!.moveTo(particle.x, particle.y);
            this.ctx!.lineTo(otherParticle.x, otherParticle.y);
            this.ctx!.strokeStyle = `rgba(255, 255, 255, ${0.1 - distance / 1000})`;
            this.ctx!.lineWidth = 1;
            this.ctx!.stroke();
          }
        });
      });

      this.animationId = requestAnimationFrame(animate);
    };

    animate();
  }

  // ИИ-генерация морфинга форм
  createMorphingShapes(element: HTMLElement): void {
    const shapes = this.generateMorphingShapes();
    element.style.background = `radial-gradient(circle at 20% 80%, ${shapes[0]} 0%, transparent 50%), 
                               radial-gradient(circle at 80% 20%, ${shapes[1]} 0%, transparent 50%), 
                               radial-gradient(circle at 40% 40%, ${shapes[2]} 0%, transparent 50%)`;
  }

  private generateMorphingShapes(): string[] {
    const colors = [
      'rgba(83, 52, 131, 0.3)',
      'rgba(45, 27, 105, 0.2)',
      'rgba(212, 175, 55, 0.1)',
      'rgba(150, 114, 89, 0.15)'
    ];
    
    return colors.map(() => colors[Math.floor(Math.random() * colors.length)]);
  }

  // ИИ-адаптивные градиенты
  generateAdaptiveGradient(element: HTMLElement, baseColor: string): void {
    const gradient = this.createAdaptiveGradient(baseColor);
    element.style.background = gradient;
  }

  private createAdaptiveGradient(baseColor: string): string {
    const hue = this.extractHue(baseColor);
    const variations = this.generateColorVariations(hue);
    
    return `linear-gradient(135deg, 
      ${variations[0]} 0%, 
      ${variations[1]} 25%, 
      ${variations[2]} 50%, 
      ${variations[3]} 75%, 
      ${variations[4]} 100%)`;
  }

  private extractHue(color: string): number {
    // Простое извлечение hue из HSL
    const match = color.match(/hsl\((\d+)/);
    return match ? parseInt(match[1]) : 200;
  }

  private generateColorVariations(baseHue: number): string[] {
    return [
      `hsl(${baseHue}, 70%, 20%)`,
      `hsl(${(baseHue + 30) % 360}, 60%, 35%)`,
      `hsl(${(baseHue + 60) % 360}, 50%, 50%)`,
      `hsl(${(baseHue + 90) % 360}, 40%, 65%)`,
      `hsl(${(baseHue + 120) % 360}, 30%, 80%)`
    ];
  }

  // ИИ-анимация текста
  animateTextWithAI(element: HTMLElement): void {
    const text = element.textContent || '';
    element.innerHTML = '';
    
    text.split('').forEach((char, index) => {
      const span = document.createElement('span');
      span.textContent = char === ' ' ? '\u00A0' : char;
      span.style.display = 'inline-block';
      span.style.animationDelay = `${index * 0.05}s`;
      span.style.animation = 'aiTextReveal 0.8s ease-out forwards';
      span.style.opacity = '0';
      span.style.transform = 'translateY(20px) rotateX(90deg)';
      element.appendChild(span);
    });

    this.addAITextStyles();
  }

  private addAITextStyles(): void {
    if (document.getElementById('ai-text-styles')) return;

    const style = document.createElement('style');
    style.id = 'ai-text-styles';
    style.textContent = `
      @keyframes aiTextReveal {
        0% {
          opacity: 0;
          transform: translateY(20px) rotateX(90deg) scale(0.8);
        }
        50% {
          opacity: 0.7;
          transform: translateY(-5px) rotateX(45deg) scale(1.1);
        }
        100% {
          opacity: 1;
          transform: translateY(0) rotateX(0deg) scale(1);
        }
      }
    `;
    document.head.appendChild(style);
  }

  // ИИ-генерация паттернов
  generateAIPattern(element: HTMLElement): void {
    const pattern = this.createAIPattern();
    element.style.backgroundImage = `url(${pattern})`;
    element.style.backgroundSize = '200px 200px';
    element.style.backgroundRepeat = 'repeat';
  }

  private createAIPattern(): string {
    const canvas = document.createElement('canvas');
    const ctx = canvas.getContext('2d');
    if (!ctx) return '';

    canvas.width = 200;
    canvas.height = 200;

    // Создаем ИИ-паттерн
    for (let i = 0; i < 20; i++) {
      ctx.beginPath();
      ctx.arc(
        Math.random() * 200,
        Math.random() * 200,
        Math.random() * 10 + 5,
        0,
        Math.PI * 2
      );
      ctx.fillStyle = `rgba(83, 52, 131, ${Math.random() * 0.3 + 0.1})`;
      ctx.fill();
    }

    return canvas.toDataURL();
  }

  // Очистка анимаций
  cleanup(): void {
    if (this.animationId) {
      cancelAnimationFrame(this.animationId);
      this.animationId = null;
    }
    if (this.canvas && this.canvas.parentElement) {
      this.canvas.parentElement.removeChild(this.canvas);
      this.canvas = null;
    }
  }
}

class Particle {
  x: number;
  y: number;
  size: number;
  vx: number;
  vy: number;
  color: string;

  constructor(x: number, y: number, size: number, vx: number, vy: number, color: string) {
    this.x = x;
    this.y = y;
    this.size = size;
    this.vx = vx;
    this.vy = vy;
    this.color = color;
  }

  update(): void {
    this.x += this.vx;
    this.y += this.vy;

    if (this.x < 0 || this.x > 800) this.vx *= -1;
    if (this.y < 0 || this.y > 600) this.vy *= -1;
  }

  draw(ctx: CanvasRenderingContext2D): void {
    ctx.beginPath();
    ctx.arc(this.x, this.y, this.size, 0, Math.PI * 2);
    ctx.fillStyle = this.color;
    ctx.fill();
  }
}
