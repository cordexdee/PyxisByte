(function(){
var n=document.getElementById('needle'),s=document.getElementById('compass');
var cur=45,tgt=45,run=false;
if(matchMedia('(prefers-reduced-motion: reduce)').matches)return;
function tick(){var d=((tgt-cur+540)%360)-180;cur+=d*.12;n.setAttribute('transform','rotate('+cur+' 200 200)');
if(Math.abs(d)>.2){requestAnimationFrame(tick)}else{run=false}}
addEventListener('mousemove',function(e){var r=s.getBoundingClientRect();
tgt=Math.atan2(e.clientY-(r.top+r.height/2),e.clientX-(r.left+r.width/2))*180/Math.PI+90;
if(!run){run=true;requestAnimationFrame(tick)}});
})();
