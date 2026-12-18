import { nextTick, onMounted, onUnmounted, watch, type Ref } from 'vue'
import { useRoute } from 'vue-router'
import gsap from 'gsap'
import { ScrollTrigger } from 'gsap/ScrollTrigger'

gsap.registerPlugin(ScrollTrigger)

export function useSmoothMotion(root: Ref<HTMLElement | null>) {
  const route = useRoute()
  let ctx: gsap.Context | undefined

  function play() {
    ctx?.revert()
    const scope = root.value
    if (!scope) return
    if (window.matchMedia('(prefers-reduced-motion: reduce)').matches) return

    const seen = (el: Element) => el.getBoundingClientRect().top < window.innerHeight * 0.92

    ctx = gsap.context(() => {
      scope.querySelectorAll<SVGGeometryElement>('[data-draw]').forEach((line) => {
        const length = line.getTotalLength()
        if (!length) return
        gsap.set(line, { strokeDasharray: length, strokeDashoffset: length })
        const draw: gsap.TweenVars = { strokeDashoffset: 0, duration: 1.35, ease: 'power2.inOut' }
        if (!seen(line)) draw.scrollTrigger = { trigger: line, start: 'top 92%', once: true }
        gsap.to(line, draw)
      })

      scope.querySelectorAll('[data-reveal]').forEach((el) => {
        const reveal: gsap.TweenVars = { y: 28, opacity: 0, duration: 0.85, ease: 'power3.out' }
        if (!seen(el)) reveal.scrollTrigger = { trigger: el, start: 'top 90%', once: true }
        gsap.from(el, reveal)
      })

      const swatches = scope.querySelectorAll('[data-swatch]')
      const grid = swatches[0]?.parentElement
      if (swatches.length && grid) {
        const pop: gsap.TweenVars = {
          y: 18,
          scale: 0.9,
          opacity: 0,
          duration: 0.65,
          stagger: 0.07,
          ease: 'power2.out',
        }
        if (!seen(grid)) pop.scrollTrigger = { trigger: grid, start: 'top 88%', once: true }
        gsap.from(swatches, pop)
      }
    }, scope)
  }

  onMounted(() => nextTick(play))
  watch(() => route.fullPath, () => nextTick(play))
  onUnmounted(() => ctx?.revert())
}
